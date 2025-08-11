using System;
using System.Collections.Generic;
using System.Linq;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;
using Lumini.DataAccess.SiplacWs;

namespace Lumini.BusinessLogic.Envios
{
    public class SiplacManager
    {
        private SiplacDataAccess _siplacDataAccess = new SiplacDataAccess();

        public List<LineaProgramaWrapper> GetLineaProgramas()
        {
            var lineasActivas = _siplacDataAccess.GetLineaProgramas();
            var lineaProgramaList = new List<LineaProgramaWrapper>();

            if (lineasActivas == null)
                return lineaProgramaList;

            foreach (var lpWs in lineasActivas)
            {
                var lineaPrograma = new LineaProgramaWrapper();
                lineaPrograma.Id = lpWs.id;
                lineaPrograma.Nombre = lpWs.linea;

                lineaProgramaList.Add(lineaPrograma);
            }
            return lineaProgramaList;
        }

        public List<ProgramaWrapper> GetProgramas(int linea, int tipoPrograma, int edicion)
        {
            var GetLineaProgramasDTO = _siplacDataAccess.GetProgramas(linea, tipoPrograma,edicion);
            var programaList = new List<ProgramaWrapper>();

            if (GetLineaProgramasDTO == null)
                return programaList;

            foreach (var elemWs in GetLineaProgramasDTO.Where(P => System.Convert.ToDateTime(P.fechaFin) >= DateTime.Today))
            {
                var programa            = new ProgramaWrapper();
                programa.Id             = elemWs.id;
                programa.Nombre         = elemWs.nombre;
                programa.Electivo       = elemWs.electivo;
                programa.CampusVirtual  = elemWs.campusVirtual;
                programa.UrlAulaVirtual = elemWs.linkZoom;
                programa.PasswordAulaVirtual = elemWs.passwordZoom;
                programa.DataValue      = programa.Id + "|" + programa.Electivo + "|" + programa.CampusVirtual + "|" + programa.UrlAulaVirtual + "|" + programa.PasswordAulaVirtual;
                
             
                programaList.Add(programa);
            }
            return programaList;
        }

        public List<EdicionWrapper> GetEdiciones(int lineaPrograma,int tipoPrograma)
        {
            var edicionList = new List<EdicionWrapper>();
            var edicionesId = _siplacDataAccess.GetEdiciones(lineaPrograma, tipoPrograma);

            if (edicionesId == null)
                return edicionList;

            foreach (var elemWs in edicionesId)
            {
                var edicion = new EdicionWrapper();
                edicion.Id = elemWs;
                edicionList.Add(edicion);
            }
            return edicionList;
        }

        public List<ModuloWrapper> GetModulos(int  IdPrograma)
        {
            var moduloList = new List<ModuloWrapper>();
            var modulosDTO = _siplacDataAccess.GetModulos(IdPrograma);

            if (modulosDTO == null)
                return moduloList;

            foreach (var elemWs in modulosDTO)
            {
                var modulo = new ModuloWrapper();
                modulo.Id = elemWs.id;
                modulo.Nombre = elemWs.nombre;
                modulo.FechaFIM = Convert.ToDateTime(elemWs.FIM);
                modulo.FechaFEM = Convert.ToDateTime(elemWs.FEM);
                modulo.DataValue = modulo.Id + "|" + modulo.FechaFIM.ToShortDateString() + "|" + modulo.FechaFEM.ToShortDateString();
                moduloList.Add(modulo);
            }
            return moduloList;
        }

        public List<MateriaWrapper> GetMaterias(int modulo)
        {
            var materiaList = new List<MateriaWrapper>();
            var materiasDTO = _siplacDataAccess.GetMaterias(modulo);

            if (materiasDTO == null)
                return materiaList;

            foreach (var elemWs in materiasDTO)
            {
                var materia = new MateriaWrapper();
                materia.Id = elemWs.id;
                materia.Nombre = elemWs.nombre + " ("+elemWs.siglasArea+")";
                materiaList.Add(materia);
            }
            return materiaList;
        }

        public object GetTipoProgramas(int lineaPrograma)
        {
            return _siplacDataAccess.GetTipoPrograma(lineaPrograma);
        }

        public List<Bloque> getBloquesByModuloAndMateria(int moduloId, int materiaId)
        {
            var bloquesDTO =  _siplacDataAccess.getBloquesByModuloAndMateria(moduloId, materiaId);
            var bloques = new List<Bloque>();

            if (bloquesDTO == null)
                return bloques;

            foreach( var bloqueDTO in bloquesDTO)
            {
                var bloque = new Bloque();
                bloque.Area = bloqueDTO.area;
                bloque.Fecha = Convert.ToDateTime( bloqueDTO.fecha);
                bloque.Materia= bloqueDTO.materia;
                bloque.Terminado = bloqueDTO.terminado;
                bloque.Titulo= bloqueDTO.nombreBloque;
                
                bloque.Turno= bloqueDTO.turno;
                bloque.IdSiplac = bloqueDTO.id;
                bloque.Aula = bloqueDTO.aula;
                bloque.TipoBloque = bloqueDTO.tipoBloque;


                if (bloqueDTO.actividades != null)
                {
                    bloque.Horario = bloqueDTO.actividades[0].horario.Substring(0, 6) + bloqueDTO.actividades.Last().horario.Substring(6);
                    foreach (var actividadDTO in bloqueDTO.actividades)
                    {
                        var actividad = new Actividad();
                        actividad.IdSiplac = actividadDTO.id;
                        actividad.Horario = actividadDTO.horario;
                        actividad.Titulo = actividadDTO.titulo;

                        if (actividadDTO.profesores != null)
                        {
                            foreach (var profesorDTO in actividadDTO.profesores)
                            {
                                var profesor = new Profesor();
                                profesor.IdSiplac = profesorDTO.id;
                                profesor.Nombre = profesorDTO.nombre;
                                profesor.Apellido = profesorDTO.apellido;
                                profesor.Titulo = profesorDTO.dear;
                                profesor.Dedicacion = profesorDTO.dedicacion;
                                actividad.Profesores.Add(profesor);
                            }
                        }

                        if (actividadDTO.materiales != null)
                        {
                            foreach (var materialDTO in actividadDTO.materiales)
                            {
                                var material = new Material();
                                material.IdSiplac = Convert.ToInt32(materialDTO.unid);
                                material.AdjuntoOriginal = new MaterialManager().SetAdjuntoOriginal(material);
                                material.Codigo = materialDTO.codigo;
                                material.EnCarpeta = materialDTO.enCarpeta;
                                material.Origen = string.IsNullOrEmpty(materialDTO.origenMaterial) ? new MaterialManager().GetOrigen(materialDTO.unid) : materialDTO.origenMaterial;
                                material.TipoId = new MaterialManager().GetTipoId(materialDTO.unid);
                                material.Tipo = materialDTO.tipo;
                                material.Titulo = materialDTO.titulo;
                                material.CodigoSiplac = materialDTO.codigo;
                                material.Comentario = materialDTO.comentario;
                                actividad.Materiales.Add(material);
                            }
                        }
                        bloque.Actividades.Add(actividad);
                    }
                    bloques.Add(bloque);
                }
            }
            return bloques.OrderBy(b=>b.Turno).ToList();
        }

        private static List<Bloque> GetBloquesWithMateriales(List<Bloque> bloques)
        {
            var BloquesWithMateriales = bloques.Where(b => b.Actividades.Any(a => a.Materiales.Count > 0));
            return BloquesWithMateriales.ToList();
        }

        #region gestion de cambio

        public void SetGestionesDeCambioMaterialesAgregados(List<GestionDeCambio> gestionesDeCambioNuevas,List<Bloque> bloques, int moduloId, int? materiaId)
        {
            var rm = new ReflectionManager();
            var gestionesDeCambio = _siplacDataAccess.GetGestionesDeCambioDeMaterial(moduloId, materiaId);
            var bloquesSiplac = new SiplacManager().getBloquesByModuloAndMateria(moduloId, (int)materiaId);

            foreach (var gestionCambio in gestionesDeCambio.Where( g => g.procesada))
            {
                if (!gestionesDeCambioNuevas.Any(g => g.IdSiplac.Equals(gestionCambio.idGestionCambio))) continue;

                if (gestionCambio.materialAgregado == null) continue;

                var materiales = bloques.Find(b => b.IdSiplac == gestionCambio.idBloque)
                    .Actividades.Find(a => a.IdSiplac == gestionCambio.idActividad)
                    .Materiales;

                var materialesSiplac = bloquesSiplac.Find(b => b.IdSiplac == gestionCambio.idBloque)
                    .Actividades.Find(a => a.IdSiplac == gestionCambio.idActividad)
                    .Materiales;

                foreach (var material in gestionCambio.materialAgregado)
                {
                    var materialAgregado = materiales.Find(m => m.IdSiplac == Convert.ToInt32(material.UNID));

                    if (materialAgregado == null)
                    {
                        var materialGestionDeCambio = materialesSiplac.Find(m => m.CodigoSiplac == material.codigo);

                        if (materialGestionDeCambio == null) continue;

                        var bloque = bloques.Find(b => b.IdSiplac == gestionCambio.idBloque);

                        rm.setIdInAllElements(materialGestionDeCambio, "IdEnvio", bloque.IdEnvio);
                        rm.setIdInAllElements(materialGestionDeCambio, "IdBloque", bloque.IdBloque);
                        rm.setIdInAllElements(materialGestionDeCambio, "IdActividad", bloque.Actividades.Find(a => a.IdSiplac == gestionCambio.idActividad).IdActividad);
                        rm.setId(materialGestionDeCambio, "IdGestionDeCambio", gestionCambio.idGestionCambio);
                        materialGestionDeCambio.EnAgregacion = true;
                        materiales.Add(materialGestionDeCambio);
                    }
                    else 
                    {
                        rm.setId(materialAgregado, "IdGestionDeCambio", gestionCambio.idGestionCambio);
                        materialAgregado.EnCarpeta = material.enCarpeta;

                        if (!materialAgregado.EnCarpeta)
                            materialAgregado.Peso = 0;

                        var materialGestionDeCambio = materialesSiplac.Find(m => m.CodigoSiplac == material.codigo);
                        if (materialGestionDeCambio != null)
                            materialAgregado.Comentario = materialGestionDeCambio.Comentario;

                        materialAgregado.EnModificacionAtributo = true;
                    }
                }
            }
        }

        public void SetGestionesDeCambioMaterialesEliminados(List<GestionDeCambio> gestionesDeCambioNuevas,List<Bloque> bloques, int moduloId, int? materiaId)
        {
            var gestionesDeCambio = _siplacDataAccess.GetGestionesDeCambioDeMaterial(moduloId, materiaId);

            foreach (var gestionCambio in gestionesDeCambio.Where(g => g.procesada))
            {
                if (gestionesDeCambioNuevas.Any(g=>g.IdSiplac.Equals(gestionCambio.idGestionCambio)))
                {
                    var materiales = bloques.Find(b => b.IdSiplac == gestionCambio.idBloque)
                                            .Actividades.Find(a => a.IdSiplac == gestionCambio.idActividad)
                                            .Materiales;


                    if (gestionCambio.materialRemovido != null)
                    {
                        foreach (var material in gestionCambio.materialRemovido)
                        {
                            gcMaterialDTO materialAgregado = null; 
                            if (gestionCambio.materialAgregado != null)
                            {
                                materialAgregado = gestionCambio.materialAgregado.SingleOrDefault(mt => mt.UNID.Equals(material.UNID));
                            }
                            
                            if (materialAgregado == null)
                            {
                                Material materialAEliminar = materiales.Find(m => m.IdSiplac == Convert.ToInt32(material.UNID) && !m.EnAgregacion);
                                if (materialAEliminar != null)
                                {
                                    materialAEliminar.EnEliminacion = true;
                                    new ReflectionManager().setId(materialAEliminar, "IdGestionDeCambio", gestionCambio.idGestionCambio);
                                }
                            }
                           
                        }
                    }
                }
            }
        }

        public void SetGestionesDeCambioBloques(List<Bloque> bloques, int moduloId, int? materiaId, int programaId, List<GestionDeCambio> gestionesDeCambioActualizadas)
        {
            var gestionesDeCambio = _siplacDataAccess.GetGestionesDeCambioDeBloque(moduloId, materiaId);
            var modulos = _siplacDataAccess.GetModulos(programaId);
            var modulo = modulos.Single(m => m.id == moduloId);

            if (gestionesDeCambio == null)
                return;

            foreach (var gestionCambio in gestionesDeCambio.Where(g => g.gcProcesada).OrderBy(gdc => gdc.idGC))
            {
                if (gestionesDeCambioActualizadas.Exists(gda => gda.IdSiplac == gestionCambio.idGC))
                    continue;

                var bloque = bloques.Find(b => b.IdSiplac == gestionCambio.idBloque);

                if (Convert.ToDateTime(modulo.fechaInicio) <= Convert.ToDateTime(gestionCambio.fechaNueva) &&
                    Convert.ToDateTime(modulo.fechaFin) >= Convert.ToDateTime(gestionCambio.fechaNueva))
                {
                    // si es parte de nuestro envio
                    if (bloque != null)
                    {
                        bloque.EnEliminacion = false;
                        bloque.Fecha = Convert.ToDateTime(gestionCambio.fechaNueva);
                        bloque.Turno = gestionCambio.turnoNuevo;
                    }
                }
                else 
                {
                    // si lo cambiaron a otro módulo que no pertece a este envío:
                    if (bloque != null)
                    {
                        foreach (var actividades in bloque.Actividades)
                            foreach (var material in actividades.Materiales)
                            {
                                material.EnEliminacion = true;
                                new ReflectionManager().setId(material, "IdGestionDeCambio", gestionCambio.idGC);
                            }
                        bloque.EnEliminacion = true;
                    }

                }

            }
        }

        public void SetGestionesDeCambioProfesores(List<Bloque> bloques, int moduloId, int? materiaId)
        {
            
            var gestionesDeCambio = _siplacDataAccess.GetGestionesDeCambioDeProfesor(moduloId, materiaId);
            
            var rm = new ReflectionManager();
            var bloqueSiplac = GetProfesoresEnBloque( moduloId, materiaId);
            foreach (var bloque in bloques)
            {
                if (!bloque.EnEliminacion)
                {
                    foreach (var actividad in bloque.Actividades)
                    {

                        var profesoresSiplac = new List<Profesor>();
                        var bloqueS = bloqueSiplac.Find(b => b.IdSiplac == bloque.IdSiplac);

                        if (bloqueS != null)
                        {
                            var actividadS = bloqueS.Actividades.Find(a => a.IdSiplac == actividad.IdSiplac);
                            if (actividadS != null)
                            {
                                profesoresSiplac = actividadS.Profesores;
                            }
                        }
                        
                            foreach (var profesor in actividad.Profesores)
                            {
                                if (!profesoresSiplac.Any(p => p.IdSiplac.Equals(profesor.IdSiplac)))
                                {
                                    profesor.EnEliminacion = true;
                                }
                            }

                            foreach (var profesor in profesoresSiplac)
                            {
                                if (!actividad.Profesores.Any(p => p.IdSiplac.Equals(profesor.IdSiplac)))
                                {
                                    rm.setIdInAllElements(profesor, "IdEnvio", actividad.IdEnvio);
                                    rm.setIdInAllElements(profesor, "IdBloque", actividad.IdBloque);
                                    rm.setIdInAllElements(profesor, "IdActividad", actividad.IdActividad);
                                    actividad.Profesores.Add(profesor);
                                }

                            }
                        

                    }
                }
            }
        }

        /// <summary>
        /// Obtiene las nuevas gestiones de datos que no estaba guardades en la base de datos
        /// </summary>
        /// <param name="moduloId"></param>
        /// <param name="materiaId"></param>
        /// <param name="gestionesDeCambio"></param>
        /// <returns></returns>
        public List<GestionDeCambio> GetGestionesCambio(int moduloId, int? materiaId, List<GestionDeCambio> gestionesDeCambio, bool soloProcesadas)
        {
            var gestionesDeCambioMaterialSiplac = _siplacDataAccess.GetGestionesDeCambioDeMaterial(moduloId, (int)materiaId);
            if (gestionesDeCambioMaterialSiplac != null)
            {
                if (soloProcesadas)
                    gestionesDeCambioMaterialSiplac = gestionesDeCambioMaterialSiplac.Where(g => g.procesada).ToArray<gestionCambioMaterialDTO>();

                foreach (var gestionCambioSiplac in gestionesDeCambioMaterialSiplac)
                    if (gestionesDeCambio.Find(m => m.IdSiplac == gestionCambioSiplac.idGestionCambio) == null)
                        gestionesDeCambio.Add(new GestionDeCambio(gestionCambioSiplac.idGestionCambio, gestionCambioSiplac.procesada, GestionDeCambio.TipoGestionCambio.Material, gestionCambioSiplac.idBloque, gestionCambioSiplac.idActividad));
            }

            var gestionesDeCambioProfesor = _siplacDataAccess.GetGestionesDeCambioDeProfesor(moduloId, materiaId);
            if (gestionesDeCambioProfesor != null)
            {
                if (soloProcesadas)
                    gestionesDeCambioProfesor = gestionesDeCambioProfesor.Where(g => g.procesada).ToArray<gestionCambioProfesorDTO>();

                foreach (var gestionCambioSiplac in gestionesDeCambioProfesor)
                    if (gestionesDeCambio.Find(m => m.IdSiplac == gestionCambioSiplac.idGC) == null)
                        gestionesDeCambio.Add(new GestionDeCambio(gestionCambioSiplac.idGC, gestionCambioSiplac.procesada, GestionDeCambio.TipoGestionCambio.Profesor, gestionCambioSiplac.idBloque));
            }

            var gestionesDeCambioBloqueSiplac = _siplacDataAccess.GetGestionesDeCambioDeBloque(moduloId, materiaId);
            if (gestionesDeCambioBloqueSiplac != null)
            {
                if (soloProcesadas)
                    gestionesDeCambioBloqueSiplac = gestionesDeCambioBloqueSiplac.Where(g => g.gcProcesada).ToArray<gestionCambioBloqueDTO>();

                foreach (var gestionCambioSiplac in gestionesDeCambioBloqueSiplac)
                {
                    
                    if (gestionesDeCambio.Find(m => m.IdSiplac == gestionCambioSiplac.idGC && m.IdBloqueSiplac==gestionCambioSiplac.idBloque) == null)
                        gestionesDeCambio.Add(new GestionDeCambio(gestionCambioSiplac.idGC, gestionCambioSiplac.gcProcesada, GestionDeCambio.TipoGestionCambio.Bloque, gestionCambioSiplac.idBloque));
                }
            }
            return gestionesDeCambio;
        }

        /// <summary>
        /// Obtiene los profesores que hay en un bloque
        /// </summary>
        /// <param name="moduloId"></param>
        /// <param name="materiaId"></param>
        /// <returns></returns>
        public List<Bloque> GetProfesoresEnBloque(int moduloId, int? materiaId)
        {
            var bloquesDTO = _siplacDataAccess.getBloquesByModuloAndMateria(moduloId, (int)materiaId);
            var bloques = new List<Bloque>();

            if (bloquesDTO == null)
                return bloques;

            foreach (var bloqueDTO in bloquesDTO)
            {
                var bloque = new Bloque();
                bloque.IdSiplac = bloqueDTO.id;
                if (bloqueDTO.actividades != null)
                {
                    foreach (var actividadDTO in bloqueDTO.actividades)
                    {
                        var actividad = new Actividad();
                        actividad.IdSiplac = actividadDTO.id;

                        if (actividadDTO.profesores != null)
                        {
                            foreach (var profesorDTO in actividadDTO.profesores)
                            {
                                var profesor = new Profesor();
                                profesor.IdSiplac = profesorDTO.id;
                                profesor.Nombre = profesorDTO.nombre;
                                profesor.Apellido = profesorDTO.apellido;
                                profesor.Dedicacion = profesorDTO.dedicacion;
                                actividad.Profesores.Add(profesor);
                            }
                        }
                        bloque.Actividades.Add(actividad);
                    }
                    bloques.Add(bloque);
                }
            }
            return bloques;
        }

        #endregion



        
    }
}
