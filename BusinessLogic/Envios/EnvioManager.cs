using System;
using System.Collections.Generic;
using System.Linq;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Transactions;
using Lumini.Common;
using Lumini.BusinessLogic.Security;
using Lumini.DataAccess.PAC_Ws;
using Lumini.BusinessEntities;
using Newtonsoft.Json;

namespace Lumini.BusinessLogic.Envios
{
    public class EnvioManager
    {
        private EnvioDataAccess _envioDataAccess = new EnvioDataAccess();
        UsuarioManager _usuarioManager = new UsuarioManager();
        private DestinatarioManager _destinatarioManager = new DestinatarioManager();
        private ReflectionManager _reflectionManager = new ReflectionManager();
        private NotificacionOperativaManager _notificacionOperativaManager = new NotificacionOperativaManager();
        private SecurityManager _securityManager = new SecurityManager();
        private PacManager _pm = new PacManager();

        public enum EstadoEnvio
        {
            EnRevision = 1,
            AprobacionSolicitada = 2,
            RechazadoPorCalidad = 3,
            PreAprobacionSolicitada = 4,
            Eliminado = 6,
            Enviado = 7,
            RevisadoPorCalidad = 8,
            AprobadoPorCalidad = 9,
            RechazadoPorGestionDeCambio = 10
        }

        private readonly Dictionary<int, List<int>> _diccionarioWorkflow = new Dictionary<int, List<int>>
        {
            {0, new List<int> {1, 2}},
            {1, new List<int> {2}},
            {2, new List<int> {3, 4, 9, 10}},
            {3, new List<int> {8}},
            {4, new List<int> {3, 9, 10}},
            {8, new List<int> {7, 10}},
            {9, new List<int> {7, 10}},
            {10, new List<int> {2, 8}}
        };


        /// <summary>
        /// Retorna un objeto <see cref="Envio"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Envio" /></param>
        /// <returns>Un objeto <see cref="Envio"/>.</returns>
        public Envio GetFromID(int id)
        {
            Envio envio = _envioDataAccess.Get(id);
            return envio;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Envio"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Envio" /></param>
        /// <returns>Un objeto <see cref="Envio"/>.</returns>
        public Envio Get(int id)
        {
            Envio envio = GetEnvioSinGestionesDeCambio(id,true);
            envio.Destinatarios = _destinatarioManager.GetListPersistidos(envio);
            envio.Equipos = _destinatarioManager.GetAllEquipos(envio);
            new DestinatarioManager().ExisteInformacionCredenciales(envio.Destinatarios);
            _destinatarioManager.ValidarMails(envio.Destinatarios);

           
            var programa = new SiplacManager().GetProgramas(envio.IdLineaPrograma, envio.IdTipoPrograma, Convert.ToInt32(envio.Edicion)).Where(s => s.Id == envio.IdPrograma).First();
            envio.UrlAulaVirtual = programa.UrlAulaVirtual;
            envio.PasswordAulaVirtual = programa.PasswordAulaVirtual;
           

            //Si el envío no está en poder de CPGD entonces traigo solamente los materiales guardados y no traigo las CDG ni los
            //materiales actualizados desde SIPLAC, solo me quedo con lo grabado en la Base de Datos.
            //Si el envío está en poder de CPGD (Enviado, EnRevision, RechazadoPorCalidad, RechazadoPorGestionDeCambio) traigo todos los cambios de SIPLAC, mas las gestiones de cambio, más los datos guardados
            //en la Base de datos.
            if (envio.IdEstado == (int)EstadoEnvio.Enviado || 
                envio.IdEstado == (int)EstadoEnvio.EnRevision || 
                envio.IdEstado == (int)EstadoEnvio.RechazadoPorCalidad || 
                envio.IdEstado == (int)EstadoEnvio.RechazadoPorGestionDeCambio)
            {
                envio.GestionesDeCambio = GetNuevasGestionesDeCambio(envio, true);
                ProcesarCambiosSinGDC(envio);
                SetGestionesDeCambio(envio);
            }
            return envio;
        }


        /// <summary>
        /// Obtiene un Envío sin Planificación Académica, sin gestiones de cambio, sin materiales. 
        /// Solo carga los destinatarios, los procesa y los valida uno por uno Seteando ADNickName, informaciónCredenciales y Mail.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Envio ValidarDestinatarios(int id, List<Destinatario> destinatariosCRM)
        {
            Envio envio = _envioDataAccess.Get(id);
            envio.Destinatarios = new DestinatarioManager().GetList(envio);

            foreach (var destinatario in envio.Destinatarios)
            {
                if (!destinatario.EnEliminacion)
                {
                    if (!destinatario.enviado)
                    {
                        if (string.IsNullOrEmpty(destinatario.Nombre) || string.IsNullOrEmpty(destinatario.Apellido) || string.IsNullOrEmpty(destinatario.Documento) || string.IsNullOrEmpty(destinatario.TipoDocumento) || string.IsNullOrEmpty(destinatario.EMail))
                        {
                            new ReflectionManager().setIdInAllElements(destinatario, "IdEnvio", envio.IdEnvio); 
                            destinatariosCRM.Add(destinatario);
                        }
                        else
                        {
                            //Se Auditan y se validan las 3 propiedades que pueden estar mal para un Destinatario no Enviado:
                            // AdNickName
                            // InformacionCredenciales
                            // Mail
                            _destinatarioManager.SetADUserPrincipalName(destinatario);
                            _destinatarioManager.CredencialesGuardadas(destinatario);
                            _destinatarioManager.ValidarMail(destinatario);
                        }
                }
                else
                {
                    //Si el destinatario se encuentra Enviado, Reseteo las propiedades para que no se genere una notificación
                    //a Help-Desk y para que no me aparezca un Destinatario Enviado con una marca X de Conflicto. Se asume que si
                    //fue enviado alguna vez, tenía Credenciales, ADNickName y Mail validados correctamente.
                    destinatario.InformacionCredenciales = true;
                    destinatario.EliminarCredenciales = false;
                    destinatario.EmailVerificado = true;
                }
            }
            }
            return envio;
        }


        /// <summary>
        /// Retorna un objeto <see cref="Envio"/>, que fue aprobado/revisado por Calidad segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Envio" /></param>
        /// <returns>Un objeto <see cref="Envio"/>.</returns>
        public Envio GetDatosAprobados(int id)
        {
            Envio envio = _envioDataAccess.Get(id);
            envio.Bloques = new BloqueManager().GetList(envio.IdEnvio);
            envio.estado = new EstadoManager().Get(envio.IdEstado);            
            envio.GestionesDeCambio = GetNuevasGestionesDeCambio(envio, true);
            return envio;
        }

        public bool ActualizarPropiedadesBloque(Bloque bloque,Bloque bloqueSiplac)
        {
            var cambio = false;

            bloque.Fecha = Convert.ToDateTime(bloqueSiplac.Fecha);
            bloque.Titulo = bloqueSiplac.Titulo;
            bloque.Terminado = bloqueSiplac.Terminado;
            bloque.EnEliminacion = false;
            bloque.Turno = bloqueSiplac.Turno;
            bloque.Aula = bloqueSiplac.Aula;

            if (string.IsNullOrEmpty(bloqueSiplac.Materia))
            {
                if (!bloque.Materia.ToLower().Trim().Equals(bloqueSiplac.Materia.ToLower().Trim()))
                {
                    bloque.Materia = bloqueSiplac.Materia;
                    cambio = true;
                }
            }
            else
            {
                //area
                if (!bloque.Area.ToLower().Trim().Equals(bloqueSiplac.Area.ToLower().Trim()))
                {
                    bloque.Area = bloqueSiplac.Area;
                    cambio = true;
                }

                //materia
                if (!bloque.Materia.ToLower().Trim().Equals(bloqueSiplac.Materia.ToLower().Trim()))
                {
                    bloque.Materia = bloqueSiplac.Materia;
                    cambio = true;
                }
            }



            var horario = bloqueSiplac.Actividades.First().Horario.Substring(0, 6) + bloqueSiplac.Actividades.Last().Horario.Substring(6);

            if (bloque.Horario != horario)
            {
                bloque.Horario = horario;
                cambio = true;
            }

            return cambio;
        }

        private void ActualizarPropiedadesActividad(Actividad actividad, Actividad actividadSiplac) {
            actividad.Horario = actividadSiplac.Horario;
            actividad.Titulo = actividadSiplac.Titulo;
        }

        public bool RegenerarEnviosAprobados(Envio envio)
        {
            bool regenera = false;
            //Merge de datos SIPLAC y Envio de base de datos
            var bloquesSiplac = new SiplacManager().getBloquesByModuloAndMateria(envio.IdModulo, envio.IdMateria);

            //Elimina datos que no estén mas en SIPLAC y si en la base
            foreach (var bloqueEnvio in envio.Bloques)
            {
                if (!bloquesSiplac.Exists(bl => bl.IdSiplac.Equals(bloqueEnvio.IdSiplac)))
                {
                    bloqueEnvio.EnEliminacion = true;
                    regenera = true;
                }
                else
                {
                    foreach (var actividadEnvio in bloqueEnvio.Actividades)
                    {
                        if (!bloquesSiplac.Single(bl => bl.IdSiplac.Equals(bloqueEnvio.IdSiplac)).Actividades.Exists(ac => ac.IdSiplac.Equals(actividadEnvio.IdSiplac)))
                        {
                            actividadEnvio.EnEliminacion = true;
                            regenera = true;
                        }
                    }
                }
            }
            
            //Agrega datos nuevos de SIPLAC no existentes en envío, y actualiza propiedades de los existentes.
            foreach (var b in bloquesSiplac)
            {
                if (!envio.Bloques.Exists(bl => bl.IdSiplac.Equals(b.IdSiplac)))
                {
                    var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Bloque, b.IdSiplac);
                    envio.GestionesDeCambio.Add(gc);
                }
                else
                {
                    //Este metodo actualiza fecha, hora y aula de un bloque.
                    var bloque = envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac));
                    if (ActualizarPropiedadesBloque(bloque, b))
                        regenera = true;

                    foreach (var a in b.Actividades)
                    {
                        if (!envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac)).Actividades.Exists(ac => ac.IdSiplac.Equals(a.IdSiplac)))
                        {
                            var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Bloque, b.IdSiplac);
                            envio.GestionesDeCambio.Add(gc);
                        }
                        else
                        {
                            ActualizarPropiedadesActividad(envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac)).Actividades.Single(ac => ac.IdSiplac.Equals(a.IdSiplac)), a);
                        }
                    }
                }
            }
            return regenera;
        }

        private void ProcesarCambiosSinGDC(Envio envio)
        {
            //Merge de datos SIPLAC y Envio de base de datos
            
                var bloquesSiplac = new SiplacManager().getBloquesByModuloAndMateria(envio.IdModulo, envio.IdMateria);
                //Elimina datos que no estén mas en SIPLAC y si en la base
                foreach (var bloqueEnvio in envio.Bloques)
                {
                    if (!bloquesSiplac.Exists(bl => bl.IdSiplac.Equals(bloqueEnvio.IdSiplac)))
                    {
                        foreach (var actividad in bloqueEnvio.Actividades)
                        {
                            foreach (var material in actividad.Materiales)
                                material.EnEliminacion = true;
                        }
                        bloqueEnvio.EnEliminacion = true;
                    }
                    else
                    {
                        foreach (var actividadEnvio in bloqueEnvio.Actividades)
                        {
                            if (!bloquesSiplac.Single(bl => bl.IdSiplac.Equals(bloqueEnvio.IdSiplac)).Actividades.Exists(ac => ac.IdSiplac.Equals(actividadEnvio.IdSiplac)))
                                actividadEnvio.EnEliminacion = true;
                        }
                    }

                }


                //Agrega datos nuevos de SIPLAC no existentes en envío, y actualiza propiedades de los existentes.
                foreach (var b in bloquesSiplac)
                {


                    if (!envio.Bloques.Exists(bl => bl.IdSiplac.Equals(b.IdSiplac)))
                    {
                        var rm = new ReflectionManager();

                        rm.setIdInAllElements(b, "IdEnvio", envio.IdEnvio);
                        
                        var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Bloque, b.IdSiplac);
                        envio.GestionesDeCambio.Add(gc);

                        foreach (var actividad in b.Actividades)
                        {
                            foreach (var materialGestionDeCambio in actividad.Materiales)
                                materialGestionDeCambio.EnAgregacion = true;
                        }
                        envio.Bloques.Add(b);
                    }
                    else
                    {
                        var bloque = envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac));
                        if (b.Fecha != bloque.Fecha || b.Aula != bloque.Aula || bloque.Horario != b.Actividades.First().Horario.Substring(0, 6) + b.Actividades.Last().Horario.Substring(6))
                        {
                            var modificacionBloque = new ModificacionBloque() { IdSiplac = bloque.IdSiplac };
                            _reflectionManager.setId(modificacionBloque, "IdBloque", bloque.IdBloque);
                            _reflectionManager.setId(modificacionBloque, "IdEnvio", bloque.IdEnvio);

                            if (b.Aula != bloque.Aula)
                            {
                                modificacionBloque.TipoCambio = ModificacionBloque.TipoCambioEnum.Aula;
                            }
                            else
                            {
                                modificacionBloque.TipoCambio = ModificacionBloque.TipoCambioEnum.Horario;
                            }
                            bloque.ModificacionesBloque.Add(modificacionBloque);
                            var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Bloque, bloque.IdSiplac);
                            envio.GestionesDeCambio.Add(gc);
                        }
                        ActualizarPropiedadesBloque(bloque, b);
                        foreach (var a in b.Actividades)
                        {
                            if (!envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac)).Actividades.Exists(ac => ac.IdSiplac.Equals(a.IdSiplac)))
                            {
                                var bloqueEnvio = envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac));
                                new ReflectionManager().setIdInAllElements(a, "IdBloque", bloqueEnvio.IdBloque);
                                new ReflectionManager().setIdInAllElements(a, "IdEnvio", bloqueEnvio.IdEnvio);
                                bloque.Actividades.Add(a);
                                var gc = new GestionDeCambio(0, true, GestionDeCambio.TipoGestionCambio.Bloque, b.IdSiplac);
                                envio.GestionesDeCambio.Add(gc);
                            }
                            else
                            {
                                ActualizarPropiedadesActividad(envio.Bloques.Single(bl => bl.IdSiplac.Equals(b.IdSiplac)).Actividades.Single(ac => ac.IdSiplac.Equals(a.IdSiplac)), a);

                            }
                        }
                    }



                }

            
        }

        private Envio GetEnvioSinGestionesDeCambio(int id,bool traerSiplac)
        {
            Envio envio = _envioDataAccess.Get(id);
            envio.Bloques = new BloqueManager().GetList(envio.IdEnvio);
            
            envio.MaterialExtracurricular = new MaterialExtracurricularManager().Get(envio.IdEnvio);
            envio.estado = new EstadoManager().Get(envio.IdEstado);
            envio.GestionesDeCambio = new GestionDeCambioManager().GetList(envio.IdEnvio);
                     
              
            return envio;
        }

        public List<Envio> GetEnvios(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, int IdEnvio, int IdEstado, DateTime? FechaDesde)
        {
            List<Envio> envios = _envioDataAccess.GetEnvios(IdLineaPrograma,idTipoPrograma, idPrograma, IdEdicion, IdModulo, IdMateria,IdEnvio, IdEstado,0 ,null, FechaDesde);
            return GetNuevasGestionesDeCambio(envios);
        }

        public List<Envio> GetEnviosId(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, int IdEstado, DateTime? FechaDesde)
        {
            return _envioDataAccess.GetIdEnvios(IdLineaPrograma,idTipoPrograma, idPrograma, IdEdicion, IdModulo, IdMateria, IdEstado,0,null, FechaDesde);
        }

        private static void SetGestionesDeCambio(Envio envio)
        {
            var sm = new SiplacManager();
            if (envio.GestionesDeCambio.Any(gc => (!gc.CambioAplicado) && gc.TipoGC == GestionDeCambio.TipoGestionCambio.Material))
            {
                List<GestionDeCambio> gestionesDeCambioNuevas = envio.GestionesDeCambio.Where(gc => !gc.CambioAplicado &&gc.TipoGC==GestionDeCambio.TipoGestionCambio.Material).ToList();
                sm.SetGestionesDeCambioMaterialesAgregados(gestionesDeCambioNuevas, envio.Bloques, envio.IdModulo, envio.IdMateria);
                sm.SetGestionesDeCambioMaterialesEliminados(gestionesDeCambioNuevas,envio.Bloques, envio.IdModulo, envio.IdMateria);
            }

            if (envio.GestionesDeCambio.Any(gc => (!gc.CambioAplicado) && gc.TipoGC == GestionDeCambio.TipoGestionCambio.Bloque))
                sm.SetGestionesDeCambioBloques(envio.Bloques, envio.IdModulo, envio.IdMateria, envio.IdPrograma, envio.GestionesDeCambio);

            if (envio.GestionesDeCambio.Any(gc => (!gc.CambioAplicado) && gc.TipoGC == GestionDeCambio.TipoGestionCambio.Profesor))
                sm.SetGestionesDeCambioProfesores(envio.Bloques, envio.IdModulo, envio.IdMateria);
        }

        public Envio Get(int IdLineaPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria)
        {
            Envio envio = new Envio();
            envio.IdModulo = IdModulo;
            envio.IdMateria = IdMateria;
            envio.Bloques = new SiplacManager().getBloquesByModuloAndMateria(IdModulo, IdMateria);
            
            if (IdMateria == -1)
                envio.Destinatarios = new CrmManager().GetParticipantesByProgramaId(idPrograma);
            else
                envio.Destinatarios = new CrmManager().GetParticipanteByMatId(IdMateria.ToString(), IdEdicion);
            
            foreach (var destinatario in envio.Destinatarios)
            {
                _destinatarioManager.SetADUserPrincipalName(destinatario);
            } 
            _destinatarioManager.ExisteInformacionCredenciales(envio.Destinatarios);
            _destinatarioManager.ValidarMails(envio.Destinatarios);
            envio.GestionesDeCambio = GetNuevasGestionesDeCambio(envio, true);
            envio.Equipos = _destinatarioManager.GetAllEquipos(envio);
            return envio;
        }

        public static Envio GetEnvioByProgramaModulo(int idPrograma, int IdModulo)
        {
            EnvioDataAccess envioaccess = new EnvioDataAccess();
            return envioaccess.GetEnvioByProgramaModulo(idPrograma, IdModulo);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Envio"/> en la base de datos.
        /// </summary>
        /// <param name="envio">El objeto <see cref="Envio"/> a actualizar.</param>
        public void InsertOrUpdate(Envio envio,bool regeneraCarpeta, bool actualizarDestinatarios)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                if (envio.IdEnvio != -1)
                {
                    if (envio.Modified)
                    {
                        this._envioDataAccess.Update(envio);
                    }
                }
                else
                {
                    envio.LinkFrontEnd = System.Configuration.ConfigurationSettings.AppSettings["URL_FRONT_END"];
                    int id =  this._envioDataAccess.Insert(envio);
                    new ReflectionManager().setIdInAllElements(envio, "IdEnvio", id); 
                    envio.MaterialExtracurricular.esEnvioNuevo = true;
                    EnRevision(envio, envio.UsuarioCreacion);
                }
                
                //Guarda-Elimina bloques, actividades y materiales
                var bm = new BloqueManager();
                envio.Bloques.FindAll(b => b.EnEliminacion).ForEach(b => bm.Delete(b));
                envio.Bloques.RemoveAll(b => b.EnEliminacion);
                envio.Bloques.ForEach(b => bm.InsertOrUpdate(b)); 

                //RR:Mover insert en MaterialCambio acá luego del fix.
                //log de materiales agregados y eliminados
                new MaterialCambioManager().Insert(envio);

                //Saca de memoria los materiales y profesores eliminados, una vez insertado los registros de MaterialCambio.
                foreach (var bloque in envio.Bloques)
                {
                    foreach (var actividad in bloque.Actividades)
                    {
                        actividad.Materiales.RemoveAll(m => m.EnEliminacion);
                        actividad.Profesores.RemoveAll(p => p.EnEliminacion);
                    }
                }
                
                new MaterialExtracurricularManager().InsertOrUpdate(envio.MaterialExtracurricular);

                if (actualizarDestinatarios)
                {
                   
                    // Graba en base de datos los Destinatarios procesados, también elimina los destinatarios marcados como eliminados. A su vez
                    // Graba o Elimina las credenciales y crea los usuarios que no existen en el AD.
                  
                    //Destinatarios
                    var _destinatarioManager = new DestinatarioManager();

                    var destFiltrados = _destinatarioManager.FiltrarDestinatariosEliminados(envio.Destinatarios);
                    envio.Destinatarios.Clear();
                    envio.Destinatarios = destFiltrados;

                    _destinatarioManager.ValidarDestinatarios(envio.Destinatarios);
                    foreach (Destinatario destinatario in envio.Destinatarios)
                    {
                        try
                        {
                            new ReflectionManager().setIdInAllElements(destinatario, "IdEnvio", envio.IdEnvio);

                            _destinatarioManager.InsertOrUpdate(destinatario);

                            //valido si el destinatario tiene todos los datos requeridos y no está repetido.
                            //sino, se continua con el siguente
                            //_destinatarioManager.ValidarDestinatario(destinatario, envio.Destinatarios);

                            //Agrega usuario en la BD, si existe en el AD
                            if (!string.IsNullOrEmpty(destinatario.ADNickName) && !_usuarioManager.ExisteUsuario(destinatario.ADNickName))
                            {
                                var usuario = new Usuario { ADNickName = destinatario.ADNickName, Password = ((string.IsNullOrEmpty(destinatario.Password) ? null : Encryptation.Decrypt(destinatario.Password))) };
                                bool loginSuccess;
                                if (!string.IsNullOrEmpty(usuario.Password))
                                    loginSuccess = _usuarioManager.VerificarLogIn(usuario.ADNickName, usuario.Password);
                                else
                                    loginSuccess = true;

                                if (loginSuccess)
                                    _usuarioManager.GuardarUsuario(usuario);
                            }
                        
                        }
                        catch (Exception ex)
                        {
                            //Log en archivo de texto
                            Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.ActualizarDestinatarios);

                            //Notifica vía mail log
                          //  NotificacionManager.NotificarMailLog(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.ActualizarDestinatarios);
                        }

                    }

                }

                //Re-Generación de carpeta
                if (regeneraCarpeta)
                {
                    ZipManager _zipManager = new ZipManager();
                    _zipManager.EliminarCarpetaSiguiente(envio);

                    new ZipManager().Zipear(envio);
                    this.ActualizarVersion(envio);
                    envio.Bloques.ForEach(b => bm.InsertOrUpdate(b));
                }

                //Gestiones de cambio
                var gcm = new GestionDeCambioManager();
                foreach (GestionDeCambio gestionDeCambio in envio.GestionesDeCambio)
                {
                    if (!gestionDeCambio.CambioAplicado)
                    {
                        new ReflectionManager().setId(gestionDeCambio, "IdEnvio", envio.IdEnvio);
                        gcm.Insert(gestionDeCambio);
                    }
                }

                envio.SetUnModified();
                scope.Complete();
            }
        }


        /// <summary>
        /// Graba en base de datos los Destinatarios procesados, también elimina los destinatarios marcados como eliminados. A su vez
        /// Graba o Elimina las credenciales y crea los usuarios que no existen en el AD.
        /// </summary>
        /// <param name="envio"></param>
        public void ActualizarDestinatarios(Envio envio)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                //Destinatarios
                var _destinatarioManager = new DestinatarioManager();

                var destFiltrados = _destinatarioManager.FiltrarDestinatariosEliminados(envio.Destinatarios);
                envio.Destinatarios.Clear();
                envio.Destinatarios = destFiltrados;

               
                foreach (Destinatario destinatario in envio.Destinatarios)
                {
                    try
                    {
                        if (destinatario.enviado)
                            continue;
                        
                        new ReflectionManager().setIdInAllElements(destinatario, "IdEnvio", envio.IdEnvio);


                        //Persiste en este momento los datos de cada Destinatario en la DB en la tabla Envio_Destinatario. Los marcados para "Eliminar" ya fueron borrados
                        //de la memoria del servidor y de la base de datos en el paso anterior (_destinatarioManager.FiltrarDestinatariosEliminados(envio.Destinatarios))
                        _destinatarioManager.InsertOrUpdate(destinatario);
                       
                         //valido si el destinatario tiene todos los datos requeridos y no está repetido.
                         //sino, se continua con el siguente
                        _destinatarioManager.ValidarDestinatario(destinatario, envio.Destinatarios);

                        //AgregarActualiza Usuarios en AD
                        Destinatario desti = new Destinatario();
                        desti = _destinatarioManager.AgregarDestinatarioAD(destinatario, envio);

                        //Si el Destinatario tiene un ADNickName y no tiene credenciales guardadas, las verifica contra el AD y en caso
                        //de ser exitosas, las guarda en la DB.
                        if (!string.IsNullOrEmpty(desti.ADNickName) && !_usuarioManager.ExisteUsuario(desti.ADNickName))
                        {
                            var usuario = new Usuario { ADNickName = desti.ADNickName, Password = ((string.IsNullOrEmpty(desti.Password) ? null : Encryptation.Decrypt(desti.Password))) };
                            bool loginSuccess;
                            if (!string.IsNullOrEmpty(usuario.Password))
                                loginSuccess = _usuarioManager.VerificarLogIn(usuario.ADNickName, usuario.Password);
                            else
                                loginSuccess = true;

                            if (loginSuccess)
                            {
                                _usuarioManager.GuardarUsuario(usuario);
                                desti.InformacionCredenciales = true;
                            }
                        }
                    }
                    catch (ArgumentNullException ex)
                    {
                        //Log en archivo de texto
                        Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.ActualizarDestinatarios);
                    }
                    catch (Exception ex)
                    {
                        //Log en archivo de texto
                        Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.ActualizarDestinatarios);
                        
                        //Notifica vía mail log
                        NotificacionManager.NotificarHelpDeskUsuarioAD(ex.Message, BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.ActualizarDestinatarios);
                    }
                }

                envio.SetUnModified();
                scope.Complete();
            }
        }

        /// <summary>
        /// Actualiza en base de datos los Destinatarios procesados.
        /// </summary>
        /// <param name="destinatario"></param>
        public void ActualizarDestinatariosMasivamente(Destinatario destinatario)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                var _destinatarioManager = new DestinatarioManager();

                    try
                    {
                        Destinatario desti = _destinatarioManager.ActualizarUsuarioMasivamenteAD(destinatario);

                        if (!string.IsNullOrEmpty(desti.ADNickName)) 
                        {
                            _usuarioManager.ActualizarADNickName(desti.ADNickName, desti.ADNickName.Split('@')[0].ToString());
                        }
                    }

                    catch (ArgumentNullException ex)
                    {
                        //Log en archivo de texto
                        Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.ActualizarDestinatarios);
                    }
                    catch (Exception ex)
                    {
                        //Log en archivo de texto
                        Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Envio, BusinessLogic.Enumeraciones.Modulos.ActualizarDestinatarios);
                    }

                destinatario.SetUnModified();
                scope.Complete();
            }
        }

        /// <summary>
        /// Graba en base de datos los Destinatarios procesados, también elimina los destinatarios marcados como eliminados. A su vez
        /// Graba o Elimina las credenciales y genera los usuarios en el AD.
        /// </summary>
        /// <param name="envio"></param>
        public void ActualizarDestinatariosEnvio(Envio envio)
        {
            //Actualiza Destinatarios del envio
            ActualizarDestinatarios(envio);

            //Notificaciones nuevos destinatarios
            
            if (envio.IdEstado == (int)EstadoEnvio.Enviado)
                {
                new DestinatarioManager().EnviarMails(envio);
            }
        }

        /// <summary>
        /// Elimina un objeto <see cref="Envio"/> y todas sus dependencias
        /// </summary>
        /// <param name="idEnvio">El atributo Id del objeto <see cref="id" /></param>
        public void Delete(int idEnvio)
        {
            Envio envio = GetEnvioSinGestionesDeCambio(idEnvio,false);
            envio.Destinatarios = new DestinatarioManager().GetListPersistidos(envio);
            envio.GestionesDeCambio = new GestionDeCambioManager().GetList(envio.IdEnvio);
            using (TransactionScope scope = new TransactionScope())
            {
                
                var dm = new DestinatarioManager();
                envio.Destinatarios.ForEach(d => dm.Delete(d));
                new MaterialExtracurricularManager().Delete(envio.MaterialExtracurricular);
                var gdcm = new GestionDeCambioManager();
                envio.GestionesDeCambio.ForEach(gc => gdcm.Delete(gc.IdGestionDeCambio,envio.IdEnvio));
                var bm = new BloqueManager();
                envio.Bloques.ForEach(b => bm.Delete(b));
                this._envioDataAccess.Delete(idEnvio);
                scope.Complete();
            }
        }

        public void SolicitarAprobacion(Envio envio, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                InsertOrUpdate(envio, true, true);
                new ZipManager().Zipear(envio);
                ActualizarVersion(envio);
                var bm = new BloqueManager();
                envio.Bloques.ForEach(bm.InsertOrUpdate);

                var aprobadores = new AprobadorManager().GetAprobadores();
                var nm = new NotificacionAprobadorManager();

                // envio de mail a los aprobadores
                foreach (var aprobador in aprobadores)
                    nm.AddNotificacionUsuario(aprobador, envio.IdEnvio);

                //Envio envio = this._envioDataAccess.Get(idEnvio);
                AprobacionSolicitada(envio, usuario);
                this._envioDataAccess.Update(envio);

                scope.Complete();
            }
        }

        public List<Envio> GetNuevasGestionesDeCambio(List<Envio> envios)
        {
            List<Envio> enviosSinErrores = new List<Envio>();
            var em = new EstadoManager();
            var sm = new SiplacManager();
            foreach (Envio envio in envios)
            {
                try
                {
                    envio.estado = em.Get(envio.IdEstado);
                    envio.GestionesDeCambio = GetNuevasGestionesDeCambio(envio, false);
                    
                    //Agrego el envío a la lista de Envíos que se retorna.
                    enviosSinErrores.Add(envio);
                }
                catch (Exception ex)
                {
                    //El envío tiene algún Error, no se retorna y se loguea el Error.
                    Lumini.BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1} <br/> {2}", ex.Message, ex.StackTrace, " IDEnvio: " + envio.IdEnvio.ToString()), BusinessLogic.Enumeraciones.Procesos.MaterialDigital, BusinessLogic.Enumeraciones.Modulos.Consulta);
                }
            }

            return enviosSinErrores;
        }

        private List<GestionDeCambio> GetNuevasGestionesDeCambio(Envio envio, bool soloProcesadas)
        {
            var GestionesDeCambioGuardas = new GestionDeCambioManager().GetList(envio.IdEnvio);
            var GestionesDeCambioActualizadas = new SiplacManager().GetGestionesCambio(envio.IdModulo, envio.IdMateria, GestionesDeCambioGuardas, soloProcesadas);
            return GestionesDeCambioActualizadas;
        }

        public List<Envio> GetEnviosAprobadores(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, int IdEnvio)
        {
            List<Envio> envios = _envioDataAccess.GetEnvios(IdLineaPrograma,idTipoPrograma, idPrograma, IdEdicion, IdModulo, IdMateria, IdEnvio, (int)EstadoEnvio.AprobacionSolicitada, 0, null, null);
            envios.AddRange(_envioDataAccess.GetEnvios(IdLineaPrograma, idTipoPrograma, idPrograma, IdEdicion, IdModulo, IdMateria, IdEnvio, (int)EstadoEnvio.PreAprobacionSolicitada, 0, null, null));
            return GetNuevasGestionesDeCambio(envios);
        }

        public List<Envio> GetEnviosIdAprobadores(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria)
        {
            return _envioDataAccess.GetIdEnvios(IdLineaPrograma,idTipoPrograma, idPrograma, IdEdicion, IdModulo, IdMateria, (int)EstadoEnvio.AprobacionSolicitada, 0, null, null);
        }

        public List<Envio> GetEnviosSecretaria(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, int IdEnvio, string UsuarioSecretaria)
        {
            List<Envio> envios = _envioDataAccess.GetEnvios(IdLineaPrograma,idTipoPrograma, idPrograma, IdEdicion, IdModulo, IdMateria, IdEnvio, (int)EstadoEnvio.PreAprobacionSolicitada, 0, UsuarioSecretaria, null);
            return GetNuevasGestionesDeCambio(envios);
        }

        public List<Envio> GetEnviosIdSecretaria(int IdLineaPrograma,int idTipoPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, string UsuarioSecretaria)
        {
            return _envioDataAccess.GetIdEnvios(IdLineaPrograma,idTipoPrograma, idPrograma, IdEdicion, IdModulo, IdMateria, (int)EstadoEnvio.PreAprobacionSolicitada, 0, UsuarioSecretaria, null);
        }

        #region Cambios de Estado y Logueo
        public void RechazarEnvio(Envio envio, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                CambioEstado(envio, (int)EstadoEnvio.RechazadoPorCalidad, usuario);
                _envioDataAccess.RechazarEnvio(envio);
                scope.Complete();
            }
        }

        public void PreaprobacionSolicitada(Envio envio, Secretaria secretaria , string comentario, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                envio.UsuarioSecretaria = secretaria.NickAD;
                CambioEstado(envio, (int) EstadoEnvio.PreAprobacionSolicitada, usuario);
                new NotificacionSecretariaManager().AddNotificacionUsuario(secretaria, envio.IdEnvio, comentario);
                scope.Complete();
            }
        }

        public void RevisadoPorCalidad(Envio envio, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                InsertOrUpdate(envio, true, false);
                CambioEstado(envio, (int) EstadoEnvio.RevisadoPorCalidad, usuario);
                scope.Complete();
            }
        }

        public void EnRevision(Envio envio, string usuario)
        {
            envio.IdEstado = (int)EstadoEnvio.EnRevision;
            _envioDataAccess.CambioEstado(envio);
            new EstadoLogManager().Insert(envio.IdEnvio, (int)EstadoEnvio.EnRevision, 0, usuario);
        }

        public void AprobacionSolicitada(Envio envio, string usuario)
        {
            CambioEstado(envio, (int)EstadoEnvio.AprobacionSolicitada, usuario);
        }

        public void AprobarEnvio(Envio envio, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                CambioEstado(envio, (int)EstadoEnvio.AprobadoPorCalidad, usuario);
                scope.Complete();
            }
        }

        public void RechazadoPorGC(Envio envio, string usuario)
        {
            CambioEstado(envio, (int) EstadoEnvio.RechazadoPorGestionDeCambio, usuario);
        }

        public void Enviado(Envio envio, string usuario)
        {
            CambioEstado(envio, (int)EstadoEnvio.Enviado, usuario);
        }

        //public void PreaprobacionConfirmada(Envio envio, string usuario)
        //{
        //    CambioEstado(envio, (int)EstadoEnvio.PreAprobacionConfirmada, usuario);
        //}

        public void CambioEstado(Envio envio, int idEstadoNuevo, string usuario)
        {
            var envioBd = GetFromID(envio.IdEnvio);
            var idEstadoViejo = envioBd.IdEstado;

            if (!CambioEstadoValido(idEstadoViejo, idEstadoNuevo))
            {
                var estadoViejo = new EstadoManager().Get(idEstadoViejo);
                var estadoNuevo = new EstadoManager().Get(idEstadoNuevo);
                throw new Exception("El envío se encuentra en el estado " + estadoViejo.Nombre + ", por lo que no se puede pasar al estado " + estadoNuevo.Nombre);
            }

            envio.IdEstado = idEstadoNuevo;
            _envioDataAccess.CambioEstado(envio);
            new EstadoLogManager().Insert(envio.IdEnvio, idEstadoNuevo, idEstadoViejo, usuario);
        }

        /// <summary>
        /// Valida si el envío puede pasar a un estado determinado según el workflow de estados definido.
        /// </summary>
        /// <param name="idEstadoViejo">Id del estado anterior del envío.</param>
        /// <param name="idEstadoNuevo">Id del estado al que se desea pasar al envio.</param>
        /// <returns></returns>
        public bool CambioEstadoValido(int idEstadoViejo, int idEstadoNuevo)
        {
            List<int> estadoDisponibles;
            if (_diccionarioWorkflow.ContainsKey(idEstadoViejo) && _diccionarioWorkflow.TryGetValue(idEstadoViejo, out estadoDisponibles))
            {
                return estadoDisponibles.Any(x => x.Equals(idEstadoNuevo));
            }

            return false;
        }

        #endregion

        public List<Envio> GetListEnCalidad()
        {
            return _envioDataAccess.GetListEnCalidad();
        }

        public List<Envio> GetListEnviado()
        {
            return _envioDataAccess.GetListEnviado();
        }

        /// <summary>
        /// Obtiene los Envíos activos, aquellos que se encuetran en curso o que se van a estar cursando próximamente, sin límite de
        /// Fechas máximas, trae todos los activos sin importar cuando se van a cursar. No trae envíos cuyo último bloque del módulo
        /// fue cursado ayer.
        /// </summary>
        /// <returns></returns>
        public List<Envio> GetActivos()
        {
            return _envioDataAccess.GetActivos();
        }

        /// <summary>
        /// Obtiene todo los Envíos.
        /// </summary>
        /// <returns></returns>
        public List<Envio> GetAll()
        {
            return _envioDataAccess.GetAll();
        }

        /// <summary>
        /// Obtiene los envíos que hayan finalizado en los últimos 6 meses.
        /// </summary>
        /// <returns></returns>
        public List<Envio> GetFinalizados(int ultimosMeses)
        {
            var edicionesFinalizadas = _pm.ObtenerEdicionesFinalizadas(ultimosMeses);

            string xmlEnviosFinalizados = "<?xml version=\"1.0\" encoding=\"utf-16\"?><ArrayOfEnvios>";
            foreach (EdicionesFinalizadas edicionFinalizada in edicionesFinalizadas)
            {
                xmlEnviosFinalizados += "<Envio>" +
                                "<IdProgramaSiplac>" + edicionFinalizada.IdProgramaSiplac + "</IdProgramaSiplac>" +
                                "</Envio>";
            }
            xmlEnviosFinalizados += "</ArrayOfEnvios>";

            return _envioDataAccess.GetFinalizados(xmlEnviosFinalizados);
        }

        /// <summary>
        /// Obtiene los envíos que hayan finalizado en los últimos 6 meses.
        /// </summary>
        /// <returns></returns>
        public List<Envio> GetEnviosProgramasTerminados()
        {
            return _envioDataAccess.GetEnviosProgramasTerminados();
        }

        public Envio GetUltimoModulo(int idPrograma, int idEnvio)
        {
            return _envioDataAccess.GetUltimoModulo(idPrograma, idEnvio);
        }

        public List<Envio> GetListEnviadoEliminador()
        {
            return _envioDataAccess.GetListEnviadoEliminador();
        }

        public bool EnvioExistente(int idPrograma, int idModulo, int idMateria) {
            return _envioDataAccess.EnvioExistente(idPrograma, idModulo, idMateria);
        }

        public void ActualizarVersion(Envio envio)
        {
            _envioDataAccess.ActualizarVersion(envio);
        }

        public bool PrimerEnvioPrograma(int idPrograma)
        {
            return new SiplacManager().GetModulos(idPrograma).Count.Equals(1);
        }
    }
}
