using System;
using System.Collections.Generic;
using System.Linq;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Transactions;
using Lumini.Common;
using Lumini.BusinessLogic.Security;
using Lumini.DataAccess.PAC_Ws;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.DataAccess.EnviosDRM;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities;
using Lumini_PDF_Encryptation;
using System.Configuration;
using System.IO;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class EnvioDRMManager
    {
        private EnvioDRMDataAccess _envioDRMDataAccess                              = new EnvioDRMDataAccess();
        UsuarioDRMManager _usuarioDRMManager                                        = new UsuarioDRMManager();
        private DestinatarioDRMManager _destinatarioDRMManager                      = new DestinatarioDRMManager();
        private MaterialDRMManager _materialDRMManager                              = new MaterialDRMManager();
        private MaterialAdjuntoDRMManager _materialAdjuntoDRMManager                = new MaterialAdjuntoDRMManager();
        private ReflectionManager _reflectionManager                                = new ReflectionManager();
        private SecurityManager _securityManager                                    = new SecurityManager();
        //private PacManager _pm = new PacManager();

        public enum EstadoDRMEnvio
        {
            EnRevision = 1,
            AprobacionSolicitada = 2,
            Rechazado = 3,
            Eliminado = 6,
            Enviado = 7,
            Aprobado = 9
        }

        private readonly Dictionary<int, List<int>> _diccionarioWorkflow = new Dictionary<int, List<int>>
        {
            {0, new List<int> {1, 2}},
            {1, new List<int> {2}},
            {2, new List<int> {3, 9}},
            {3, new List<int> {2}},
            {9, new List<int> {7,}}
        };


        /// <summary>
        /// Retorna un objeto <see cref="Envio"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Envio" /></param>
        /// <returns>Un objeto <see cref="Envio"/>.</returns>
        public EnvioDRM GetFromID(int id)
        {
            EnvioDRM envio = _envioDRMDataAccess.Get(id);
            return envio;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Envio"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Envio" /></param>
        /// <returns>Un objeto <see cref="Envio"/>.</returns>
        public EnvioDRM Get(int id)
        {
            EnvioDRM envio          = _envioDRMDataAccess.Get(id);
            envio.Destinatarios     = _destinatarioDRMManager.GetListPersistidos(envio);
         //   _destinatarioDRMManager.ValidarMails(envio.Destinatarios);

            envio.Materiales        = _materialDRMManager.GetList(envio);
            envio.MaterialAdjuntos  = _materialAdjuntoDRMManager.GetList(envio);

            envio.estado            = new EstadoDRMManager().Get(envio.IdEstado);

            return envio;
        }


        
        /// <summary>
        /// Retorna un objeto <see cref="Envio"/>, que fue aprobado/revisado por Calidad segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Envio" /></param>
        /// <returns>Un objeto <see cref="Envio"/>.</returns>
        public EnvioDRM GetDatosAprobados(int id)
        {
            EnvioDRM envio = _envioDRMDataAccess.Get(id);
            envio.estado = new EstadoDRMManager().Get(envio.IdEstado);            
          
            return envio;
        }



        public List<EnvioDRM> GetEnvios( int IdEnvio, int IdEstado, DateTime? FechaDesde, string Descripcion)
        {
            List<EnvioDRM> envios = _envioDRMDataAccess.GetEnvios(IdEnvio, IdEstado, 0, null, FechaDesde, Descripcion);

            envios.ForEach(e => e.estado = new EstadoDRMManager().Get(e.IdEstado));
          
            return envios;
        }

        public List<EnvioDRM> GetEnviosId(int IdEstado, DateTime? FechaDesde)
        {
            return _envioDRMDataAccess.GetIdEnvios(IdEstado, 0, null, FechaDesde);
        }

     

        /// <summary>
        /// Actualiza un objeto <see cref="Envio"/> en la base de datos.
        /// </summary>
        /// <param name="envio">El objeto <see cref="Envio"/> a actualizar.</param>
        public void InsertOrUpdate(EnvioDRM envio,bool regeneraCarpeta, bool actualizarDestinatarios)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                if (envio.IdEnvio != -1)
                {
                    if (envio.Modified)
                    {
                        this._envioDRMDataAccess.Update(envio);
                       
                    }

                    new ReflectionManager().setIdInAllElements(envio, "IdEnvio", envio.IdEnvio); 
                }
                else
                {
                    envio.LinkFrontEnd = System.Configuration.ConfigurationSettings.AppSettings["URL_FRONT_END_DRM"];
                    int id = this._envioDRMDataAccess.Insert(envio);
                    new ReflectionManager().setIdInAllElements(envio, "IdEnvio", id); 
                  
                    EnRevision(envio, envio.UsuarioCreacion);
                }
                
                if (actualizarDestinatarios)
                {
                    //Destinatarios
                    var _destinatarioManager = new DestinatarioDRMManager();

                    var destFiltrados = _destinatarioManager.FiltrarDestinatariosEliminados(envio.Destinatarios);
                    envio.Destinatarios.Clear();
                    envio.Destinatarios = destFiltrados;

                    _destinatarioManager.ValidarDestinatarios(envio.Destinatarios);

                    foreach (DestinatarioDRM destinatario in envio.Destinatarios)
                    {
                        new ReflectionManager().setIdInAllElements(destinatario, "IdEnvio", envio.IdEnvio);

                        if (!envio.isPublishing)
                        {
                            if (!_usuarioDRMManager.ExisteUsuario(destinatario.Usuario.UserName))
                            {
                                //Si no esta creado, lo creo
                                _usuarioDRMManager.GuardarUsuario(destinatario.Usuario);
                                new ReflectionManager().setIdInAllElements(destinatario, "IdUsuario", destinatario.Usuario.UsuarioID);
                            }
                            else
                            {
                                //Si está creado, lo actualizo con los datos actuales
                                var usuario = _usuarioDRMManager.Get(destinatario.Usuario.UserName);
                                usuario.Nombre = destinatario.Usuario.Nombre;
                                usuario.SegundoNombre = destinatario.Usuario.SegundoNombre;
                                usuario.Apellido = destinatario.Usuario.Apellido;
                                _usuarioDRMManager.Update(usuario);

                                new ReflectionManager().setIdInAllElements(destinatario.Usuario, "UsuarioID", usuario.UsuarioID);
                                new ReflectionManager().setIdInAllElements(destinatario, "IdUsuario", usuario.UsuarioID);
                            }
                        }
                        
                        _destinatarioManager.InsertOrUpdate(destinatario);
                    }

                }


                //Materiales
                MaterialDRMManager mm = new MaterialDRMManager();

                var matFiltrados = mm.FiltrarMaterialesEliminados(envio.Materiales);
                envio.Materiales.Clear();
                envio.Materiales = matFiltrados;
                envio.Materiales.ForEach(m => mm.InsertOrUpdate(m));


                //MaterialAdjuntos
                MaterialAdjuntoDRMManager mma = new MaterialAdjuntoDRMManager();

                var matAdjFiltrados     = mma.FiltrarMaterialesEliminados(envio.MaterialAdjuntos);
                envio.MaterialAdjuntos.Clear();
                envio.MaterialAdjuntos  = matAdjFiltrados;
                envio.MaterialAdjuntos.ForEach(ma => mma.InsertOrUpdate(ma));

                if (regeneraCarpeta)
                {
                    ZipDRMManager _zipManager   = new ZipDRMManager();
                    FileStream FileZip          = new ZipDRMManager().ZipearEnvio(envio);
                    envio.PesoZip               = FileZip.Length;

                    _envioDRMDataAccess.Update(envio);
                }
               
                envio.SetUnModified();
                scope.Complete();
            }
        }

        public void ActualizarDestinatariosEnvio(EnvioDRM envio)
        {
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                //Notificaciones nuevos destinatarios
                if (envio.IdEstado == (int)EstadoDRMEnvio.Enviado)
                {
                    new DestinatarioDRMManager().EnviarMails(envio);
                }

                envio.SetUnModified();
                scope.Complete();
            }
        }


        /// <summary>
        /// Elimina un objeto <see cref="Envio"/> y todas sus dependencias
        /// </summary>
        /// <param name="idEnvio">El atributo Id del objeto <see cref="id" /></param>
        public void Delete(int idEnvio)
        {
            EnvioDRM envio = Get(idEnvio);
            envio.Destinatarios = new DestinatarioDRMManager().GetListPersistidos(envio);
      
            using (TransactionScope scope = new TransactionScope())
            {
                
                var dm  = new DestinatarioDRMManager();
                var m   = new MaterialDRMManager();
                var mm  = new MaterialAdjuntoDRMManager();
                envio.Destinatarios.ForEach(d => dm.Delete(d));
                envio.MaterialAdjuntos.ForEach(d => mm.Delete(d.IdMaterial));
                envio.Materiales.ForEach(d => m.Delete(d));
             
                this._envioDRMDataAccess.Delete(idEnvio);
                scope.Complete();
            }
        }

        public void SolicitarAprobacion(EnvioDRM envio, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
               /* InsertOrUpdate(envio, true, true);
                new ZipDRMManager().Zipear(envio);
                ActualizarVersion(envio);

                */
                var aprobadores = new AprobadorDRMManager().GetAprobadores();
                var nm = new NotificacionAprobadorDRMManager();

                // envio de mail a los aprobadores
                foreach (var aprobador in aprobadores)
                    nm.AddNotificacionUsuario(aprobador, envio.IdEnvio);

                //Envio envio = this._envioDataAccess.Get(idEnvio);
                AprobacionSolicitada(envio, usuario);
                this._envioDRMDataAccess.Update(envio);

                scope.Complete();
            }
        }

        public List<EnvioDRM> GetEnviosAprobadores( int IdEnvio, string Descripcion)
        {
            List<EnvioDRM> envios = _envioDRMDataAccess.GetEnvios(IdEnvio, (int)EstadoDRMEnvio.AprobacionSolicitada, 0, null, null, Descripcion);

            envios.ForEach(e => e.estado = (new EstadoDRMManager()).Get(e.IdEstado));

            return envios;
        }


       /* public List<EnvioDRM> GetEnviosIdAprobadores(int IdMateria)
        {
            return _envioDRMDataAccess.GetIdEnvio( (int)EstadoDRMEnvio.AprobacionSolicitada, 0, null, null);
        }*/


        #region Cambios de Estado y Logueo
        public void RechazarEnvio(EnvioDRM envio, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                CambioEstado(envio, (int)EstadoDRMEnvio.Rechazado, usuario);
                _envioDRMDataAccess.RechazarEnvio(envio);
                scope.Complete();
            }
        }

      

        public void EnRevision(EnvioDRM envio, string usuario)
        {
            envio.IdEstado = (int)EstadoDRMEnvio.EnRevision;
            _envioDRMDataAccess.CambioEstado(envio);
            new EstadoLogDRMManager().Insert(envio.IdEnvio, (int)EstadoDRMEnvio.EnRevision, 0, usuario);
        }

        public void AprobacionSolicitada(EnvioDRM envio, string usuario)
        {
            CambioEstado(envio, (int)EstadoDRMEnvio.AprobacionSolicitada, usuario);
        }

        public void AprobarEnvio(EnvioDRM envio, string usuario)
        {
            using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew))
            {
                CambioEstado(envio, (int)EstadoDRMEnvio.Aprobado, usuario);
                scope.Complete();
            }
        }


        public void Enviado(EnvioDRM envio, string usuario)
        {
            CambioEstado(envio, (int)EstadoDRMEnvio.Enviado, usuario);
        }

        //public void PreaprobacionConfirmada(Envio envio, string usuario)
        //{
        //    CambioEstado(envio, (int)EstadoDRMEnvio.PreAprobacionConfirmada, usuario);
        //}

        public void CambioEstado(EnvioDRM envio, int idEstadoNuevo, string usuario)
        {
            var envioBd = GetFromID(envio.IdEnvio);
            var idEstadoViejo = envioBd.IdEstado;

            if (!CambioEstadoValido(idEstadoViejo, idEstadoNuevo))
            {
                var estadoViejo = new EstadoDRMManager().Get(idEstadoViejo);
                var estadoNuevo = new EstadoDRMManager().Get(idEstadoNuevo);
                throw new Exception("El envío se encuentra en el estado " + estadoViejo.Nombre + ", por lo que no se puede pasar al estado " + estadoNuevo.Nombre);
            }

            envio.IdEstado = idEstadoNuevo;
            _envioDRMDataAccess.CambioEstado(envio);
            new EstadoLogDRMManager().Insert(envio.IdEnvio, idEstadoNuevo, idEstadoViejo, usuario);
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

        public List<EnvioDRM> GetListEnCalidad()
        {
            return _envioDRMDataAccess.GetListEnCalidad();
        }

        public List<EnvioDRM> GetListEnviado()
        {
            return _envioDRMDataAccess.GetListEnviado();
        }

        public List<EnvioDRM> GetListNoEnviadoNoCaducado()
        {
            var envios  = _envioDRMDataAccess.GetListNoEnviado().ToList();
            envios.ForEach(e => e.Destinatarios = _destinatarioDRMManager.GetListPersistidos(e));

            return envios;
        }


        public List<EnvioDRM> GetListEnviadoEliminador()
        {
            return _envioDRMDataAccess.GetListEnviadoEliminador();
        }


        public void ActualizarVersion(EnvioDRM envio)
        {
            _envioDRMDataAccess.ActualizarVersion(envio);
        }


        /// <summary>
        /// Genera PDF con marca de agua
        /// </summary>
        /// <param name="idMaterial"></param>
        public static byte[] GeneraPDFconMarcaAgua(EnvioDRM envio, MaterialDRM material, UsuarioDRM usuario, bool isadjunto, string _marcaIAE, string _marcaGenerica)
        {
            string _MarcaAgua   = String.Empty;
            byte[] _buffer      = null;
            try
            {
                if (isadjunto)
                {
                    if (envio == null)
                        _MarcaAgua = ObtenerMarcaDeAgua("Material Adjunto", "1", "01-01-1990", usuario, _marcaIAE, _marcaGenerica);
                    else
                        _MarcaAgua = ObtenerMarcaDeAgua("Material Adjunto", envio.Copias.ToString(), envio.FechaCaducidad.ToString("dd/M/yyyy"), usuario, _marcaIAE, _marcaGenerica);
                }
                else
                {
                    Origen origen = (new OrigenManejador()).Get((new MaterialAcademicoManager()).Get(material.IdSiplac).IdOrigen);
                    if (envio == null)
                        _MarcaAgua = ObtenerMarcaDeAgua(origen.DescripcionCorta, "1", "01-01-1990", usuario, _marcaIAE, _marcaGenerica);
                    else
                        _MarcaAgua = ObtenerMarcaDeAgua(origen.DescripcionCorta, envio.Copias.ToString(), envio.FechaCaducidad.ToString("dd/M/yyyy"), usuario, _marcaIAE, _marcaGenerica);
                }

                _buffer = new byte[((byte[])material.Documento).Length];
                _buffer = ((byte[])material.Documento);
                if (_MarcaAgua != String.Empty)
                    _buffer = (new Watermark()).AddWaterMarkHeader(material.Documento, _MarcaAgua);

            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Generacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);

            }

            return _buffer;
        }


        /// <summary>
        /// Genera PDF con marca de agua
        /// </summary>
        /// <param name="idMaterial"></param>
        public static byte[] GeneraPDFconMarcaAgua(MaterialDRM material, UsuarioDRM usuario, string _marcaIAE, string _marcaGenerica)
        {
            string _MarcaAgua = String.Empty;
            byte[] _buffer = null;
            try
            {
                Origen origen   = (new OrigenManejador()).Get((new MaterialAcademicoManager()).Get(material.IdSiplac).IdOrigen);
                _MarcaAgua      = ObtenerMarcaDeAgua(origen.DescripcionCorta, "1", "01-01-1990", usuario, _marcaIAE, _marcaGenerica);
                   
                _buffer = new byte[((byte[])material.Documento).Length];
                _buffer = ((byte[])material.Documento);
                if (_MarcaAgua != String.Empty)
                    _buffer = (new Watermark()).AddWaterMarkHeader(material.Documento, _MarcaAgua);

            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.DRM_PDF, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);

            }

            return _buffer;
        }


        /// <summary>
        /// Genera PDF con marca de agua
        /// </summary>
        /// <param name="idMaterial"></param>
        public static byte[] GeneraPDFconMarcaAgua(EnvioDRM envio, MaterialAcademico material, UsuarioDRM usuario, string  _marcaIAE, string _marcaGenerica)
        {
            string _MarcaAgua   = String.Empty;
            byte[] _buffer      = null;
            try
            {
                Origen origen       = (new OrigenManejador()).Get(material.IdOrigen);

                if (envio == null)
                    _MarcaAgua = ObtenerMarcaDeAgua(origen.DescripcionCorta, "1", "01-01-1990", usuario,_marcaIAE,  _marcaGenerica);
                else
                    _MarcaAgua = ObtenerMarcaDeAgua(origen.DescripcionCorta, envio.Copias.ToString(), envio.FechaCaducidad.ToString("dd/M/yyyy"), usuario, _marcaIAE, _marcaGenerica);

                _buffer = new byte[((byte[])material.DocumentoPDF).Length];
                _buffer = ((byte[])material.DocumentoPDF);
                if (_MarcaAgua != String.Empty)
                    _buffer = (new Watermark()).AddWaterMarkHeader(material.DocumentoPDF, _MarcaAgua);

            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.DRM_PDF, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);

            }

            return _buffer;
        }


        /// <summary>
        /// Genera PDF con marca de agua
        /// </summary>
        /// <param name="idMaterial"></param>
        public static byte[] GeneraPDFconMarcaAgua(byte[] _documento, UsuarioDRM usuario, string _marcaIAE, string _marcaGenerica)
        {
            string _MarcaAgua = String.Empty;
            byte[] _buffer = null;
            try
            {
                 _MarcaAgua = ObtenerMarcaDeAgua("Materiales", "1", "01-01-1990", usuario, _marcaIAE, _marcaGenerica);
                   
                if (_MarcaAgua != String.Empty)
                    _buffer = (new Watermark()).AddWaterMarkHeader(_documento, _MarcaAgua);

            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.DRM_PDF, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);

            }

            return _buffer;
        }



        /// <summary>
        /// Genera PDF con marca de agua
        /// </summary>
        /// <param name="idMaterial"></param>
        public static byte[] GeneraPDFconMarcaAgua(EnvioDRM envio, MaterialDRM material, UsuarioIAEPublishing usuario, string institucion, string paraUso, string _marcaProfesor, string _marcaParticular, string _marcaMiembro, string _marcaAustral, string _marcaInstitucion, string _marcaOrganizacion)
        {
            string _MarcaAgua = String.Empty;
            byte[] _buffer = null;
            try
            {
                _MarcaAgua = ObtenerMarcaDeAgua(usuario.IdTipoUsuario, envio, usuario, material.Copias, institucion, paraUso, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion, _marcaOrganizacion);

                _buffer = new byte[((byte[])material.Documento).Length];
                _buffer = ((byte[])material.Documento);
             //   if (_MarcaAgua != String.Empty)
              //      _buffer = (new Watermark()).AddWaterMarkHeader(material.Documento, _MarcaAgua);

                 switch (usuario.IdTipoUsuario)
                  {
                      case (int)UsuarioIAEPublishingManager.TipoUsuario.Profesor:
                               _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                               _buffer = (new Watermark()).AddWaterMarkBody(_buffer, "Do not Copy");
                          break;

                      case (int)UsuarioIAEPublishingManager.TipoUsuario.Particular:
                              if (envio.Copias == 1)
                                   _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                              else
                                  _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                          break;

                      case (int)UsuarioIAEPublishingManager.TipoUsuario.Institucion:
                              if (envio.Copias == 1)
                                  _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                              else
                                  _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                          break;

                      case (int)UsuarioIAEPublishingManager.TipoUsuario.Miembro:
                           
                                  _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                                  _buffer = (new Watermark()).AddWaterMarkLeft(_buffer, _MarcaAgua);
                          break;

                      case (int)UsuarioIAEPublishingManager.TipoUsuario.Austral:
                              if (envio.Copias == 1)
                                  _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                              else
                                  _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                          break;

                      default:

                          break;
                  }

            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.DRM_PDF, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);

            }

            return _buffer;
        }


        


        private static string ObtenerMarcaDeAgua(string origen, string copias, string fechaCaducidad, UsuarioDRM usuario, string _marcaIAE, string _marcaGenerica)
        {
            try
            {
                string _MarcaAgua       = "Do not Copy";

               

                //4: Nota Tecnica
                //3: Caso
                switch (origen)
                {
                    case "IAE":

                        _MarcaAgua = _marcaIAE.Replace("|Copias|", copias).Replace("|Nombre|", usuario.Nombre).Replace("|Apellido|", usuario.Apellido).Replace("|FechaCaducidad|", fechaCaducidad);


                        break;

                    case "IESE":

                        _MarcaAgua = _marcaGenerica.Replace("|Copias|", copias).Replace("|Nombre|", usuario.Nombre).Replace("|Apellido|", usuario.Apellido).Replace("|FechaCaducidad|", fechaCaducidad);


                        break;
                    case "HA":

                        _MarcaAgua = String.Empty;

                        break;

                    default:

                        _MarcaAgua = _marcaGenerica.Replace("|Copias|", copias).Replace("|Nombre|", usuario.Nombre).Replace("|Apellido|", usuario.Apellido).Replace("|FechaCaducidad|", fechaCaducidad);

                        break;
                }

                return _MarcaAgua;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener marca de agua del material academico. Error: " + ex.Message, ex);
            }
        }



        private static string ObtenerMarcaDeAgua(int tipoUsuario, EnvioDRM envio, UsuarioIAEPublishing usuario, int copias, string institucion, string paraUso, string _marcaProfesor, string _marcaParticular, string _marcaMiembro, string _marcaAustral, string _marcaInstitucion, string _marcaOrganizacion)
        {
            try
            {
                string _MarcaAgua = "Do not Copy";

                switch (tipoUsuario)
                {
                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Profesor:

                        _MarcaAgua = _marcaProfesor.Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));

                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Particular:

                        _MarcaAgua = _marcaParticular.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|ParaUso|", paraUso).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Institucion:

                        _MarcaAgua = _marcaInstitucion.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|Institucion|", institucion).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Miembro:

                        _MarcaAgua = _marcaMiembro.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|ParaUso|", paraUso).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Austral:

                        _MarcaAgua = _marcaAustral.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|Institucion|", institucion).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.OrganizacionNoAcademica:

                        _MarcaAgua = _marcaOrganizacion.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|Institucion|", institucion).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    default:

                        _MarcaAgua = String.Empty;

                        break;
                }

                return _MarcaAgua;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener marca de agua del material academico. Error: " + ex.Message, ex);
            }
        }

        public void GenerarDesdeDecidir(int idOperacion, string paraUso, string insitucion)
        {
            try
            {
                PedidoIAEPublishing _pedido = (new PedidoIAEPublishingManager()).Get(idOperacion);

                if (_pedido == null)
                    return;

                List<PedidoIAEPDetalle> _pd     = (new PedidoIAEPDetalleManager()).GetByPedido(_pedido.Id);
                UsuarioIAEPublishing _usuario   = (new UsuarioIAEPublishingManager()).Get(_pedido.IdUsuarioIAEP);
                //string _pass = GenerarPassword((new UsuarioIAEPublishingManager()).Get(_pedido.IdUsuarioIAEP).UsuarioLogin);

                EnvioDRM _entity        = new EnvioDRM();
                _entity.Copias          = 0;
                _entity.Descripcion     = "DRM IAE PUBLISHING - " + idOperacion;
                _entity.IdEstado        = (int)EstadoDRMEnvio.Enviado;
                _entity.FechaCaducidad  = DateTime.Now.AddDays(double.Parse(System.Configuration.ConfigurationSettings.AppSettings["DIAS_CADUCIDAD"]));
                _entity.UsuarioCreacion = _usuario.UsuarioLogin;
                _entity.Usuario         = _usuario.UsuarioLogin;
                _entity.isPublishing    = true;

                //Seteo Destinatarios
                DestinatarioDRM _d      = new DestinatarioDRM();
                _d.UsuarioPublishing    = _usuario;
                _d.IdUsuarioPublishing  = _pedido.IdUsuarioIAEP;
                _d.Activo               = true;
                _d.ParaUso              = paraUso;
                _d.Institucion          = insitucion;
                
                _entity.Destinatarios.Add(_d);


                //Seteo Materiales Academicos
                foreach (PedidoIAEPDetalle _pedidoDetalle in _pd)
                {
                    
                    MaterialAcademico materialacademico = new MaterialAcademicoManager().Get(_pedidoDetalle.IdMaterialAcademico);
                    MaterialDRM material                = new MaterialDRM();

                    material.IdSiplac           = Convert.ToInt32(materialacademico.Id);
                    material.AdjuntoOriginal    = new MaterialDRMManager().SetAdjuntoOriginal(material);
                    material.Codigo             = materialacademico.Codigo;
                    material.Origen             = new MaterialDRMManager().GetOrigen(materialacademico.Id.ToString());
                    material.TipoId             = materialacademico.IdTipoMaterial;
                    material.Tipo               = materialacademico.TipoMaterial;
                    material.Titulo             = materialacademico.Titulo;
                    material.CodigoSiplac       = materialacademico.Codigo;
                    material.Comentario         = materialacademico.Observaciones;
                    material.Documento          = materialacademico.DocumentoPDF;
                    material.Copias             = _pedidoDetalle.CantidadImpresiones;
                    material.IdPedidoDetalle    = _pedidoDetalle.Id;

                    if (material.Origen.ToString() == "IESE" && (material.Tipo.ToString() == "Nota Técnica" || material.Tipo.ToString() == "Caso"))
                    {
                        byte[] file     = null;
                        var pathIESE    = ConfigurationSettings.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE_APERTURA"] + Convert.ToInt32(materialacademico.Id).ToString() + ".pdf";
                        file            = File.ReadAllBytes(pathIESE);

                        material.Documento = file;
                    }

                    _entity.Materiales.Add(material);

                }

                InsertOrUpdate(_entity, true, true);
                AprobacionSolicitada(_entity, _usuario.UsuarioLogin);
                AprobarEnvio(_entity, _usuario.UsuarioLogin); 
               // Enviado(_entity, _usuario.UsuarioLogin); 
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
