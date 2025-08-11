using System;
using System.Collections.Generic;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessEntities.SincroCampus;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;

namespace Lumini.DataAccess.Envios
{
    /// <summary>
    /// Data Access de entidades relacionadas a la sincronización de materiales
    /// </summary>
    public class SincroCampusDataAccess
    {
        private readonly EntityAdapter<MaterialSincroCampus> _materialAdapter = new EntityAdapter<MaterialSincroCampus>();
        private readonly EntityAdapter<ProfesorSincroCampus> _profesorAdapter = new EntityAdapter<ProfesorSincroCampus>();
        private readonly EntityAdapter<ActividadSincroCampus> _actividadAdapter = new EntityAdapter<ActividadSincroCampus>();
        private readonly EntityAdapter<BloqueSincroCampus> _bloqueAdapter = new EntityAdapter<BloqueSincroCampus>();
        private readonly EntityAdapter<EnvioSincroCampus> _envioAdapter = new EntityAdapter<EnvioSincroCampus>();
        private readonly EntityAdapter<MateriaSincroCampus> _materiAdapter = new EntityAdapter<MateriaSincroCampus>();
        private readonly EntityAdapter<MaterialExtracurricularSincroCampus> _materialExtraAdapter = new EntityAdapter<MaterialExtracurricularSincroCampus>(); 
        private static PropertyMappingCollection EnvioMappings { get; set; }
        private static PropertyMappingCollection MateriaMappings { get; set; }
        private static PropertyMappingCollection BloqueMappings { get; set; }
        private static PropertyMappingCollection ActividadMappings { get; set; }
        private static PropertyMappingCollection ProfesorMappings { get; set; }
        private static PropertyMappingCollection MaterialMappings { get; set; }
        private static PropertyMappingCollection MaterialExtracurricularMappings { get; set; }
        private readonly EntityAdapter<ModificacionBloque> _modificacionBloqueAdapter = new EntityAdapter<ModificacionBloque>();
        private static PropertyMappingCollection ModificacionBloqueMappings { get; set; }

        /// <summary>
        /// Inicializa los mappings
        /// </summary>
        public SincroCampusDataAccess()
        {
            InitMappings();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <param name="idMateria"></param>
        /// <returns></returns>
        public List<EnvioSincroCampus> GetEnvios(int idPrograma, int? idModulo, int? idMateria)
        {
            List<EnvioSincroCampus> envios;
            var db = DatabaseFactory.CreateDatabase();
            var parametros = new List<object> {DBNull.Value, DBNull.Value, idPrograma, DBNull.Value};

            if (idModulo.HasValue)
                parametros.Add(idModulo.Value);
            else
                parametros.Add(DBNull.Value);

            if (idMateria.HasValue)
                parametros.Add(idMateria.Value);
            else
                parametros.Add(DBNull.Value);

            parametros.Add(DBNull.Value);
            parametros.Add(DBNull.Value);
            parametros.Add(DBNull.Value);
            parametros.Add(DBNull.Value);
            parametros.Add(DBNull.Value);

            using (var reader = db.ExecuteReader("Envio_Get_Envios_sp", parametros.ToArray()))
            {
                envios = (List<EnvioSincroCampus>)_envioAdapter.Execute(reader, EnvioMappings);
            }

            return envios;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <param name="idMateria"></param>
        /// <returns></returns>
        public List<BloqueSincroCampus> GetBloques(int idPrograma, int idModulo, int idMateria)
        {
            List<BloqueSincroCampus> bloques;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_SincroCampus_Bloque_Get_sp", idPrograma, idModulo, idMateria, DBNull.Value, DBNull.Value, DBNull.Value))
            {
                bloques = (List<BloqueSincroCampus>)_bloqueAdapter.Execute(reader, BloqueMappings);
            }

            return bloques;
        }

        public List<BloqueSincroCampus> GetBloques(int idPrograma, int idModulo, string materia, string area)
        {
            List<BloqueSincroCampus> bloques;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_SincroCampus_BloquePorMateria_Get_sp", idPrograma, idModulo, materia, area))
            {
                bloques = (List<BloqueSincroCampus>)_bloqueAdapter.Execute(reader, BloqueMappings);
            }

            return bloques;
        } 

        /// <summary>
        /// Obtiene las materias del Programa y Modulo indicado.
        /// </summary>
        /// <param name="idPrograma"></param>
        /// <param name="idModulo"></param>
        /// <returns></returns>
        public IList<MateriaSincroCampus> GetMaterias(int idPrograma, int idModulo)
        {
            IList<MateriaSincroCampus> materias;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_SincroCampus_Materias_Get_sp", idPrograma, idModulo))
            {
                materias = _materiAdapter.Execute(reader, MateriaMappings);
            }

            return materias;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idEnvio"></param>
        /// <param name="idBloque"></param>
        /// <returns></returns>
        public List<ActividadSincroCampus> GetActividades(int idEnvio, int idBloque)
        {
            List<ActividadSincroCampus> actividades;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_Actividad_Get_sp", DBNull.Value, idBloque, idEnvio))
            {
                actividades = (List<ActividadSincroCampus>)_actividadAdapter.Execute(reader, ActividadMappings);
            }

            return actividades;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idEnvio"></param>
        /// <param name="idBloque"></param>
        /// <param name="idActividad"></param>
        /// <returns></returns>
        public List<ProfesorSincroCampus> GetProfesores(int idEnvio, int idBloque, int idActividad)
        {
            List<ProfesorSincroCampus> profesores;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_Profesor_Get_sp", idEnvio, idActividad, idBloque, DBNull.Value))
            {
                profesores = (List<ProfesorSincroCampus>)_profesorAdapter.Execute(reader, ProfesorMappings);
            }

            return profesores;
        }

        /// <summary>
        /// Obtiene los materiales según bloque y actividad
        /// </summary>
        /// <param name="idBloque">Id del bloque</param>
        /// <param name="idActividad">Id de la actividad</param>
        /// <returns>Materiales correspondientes al bloque y actividad</returns>
        public List<MaterialSincroCampus> GetMateriales(int idBloque, int idActividad)
        {
            List<MaterialSincroCampus> materiales;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_SincroCampus_Material_Get_sp", idActividad, idBloque, "es"))
            {
                materiales = (List<MaterialSincroCampus>)_materialAdapter.Execute(reader, MaterialMappings);
            }

            return materiales;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="idBloque"></param>
        /// <param name="idEnvio"></param>
        /// <returns></returns>
        public List<ModificacionBloque> GetList(int idBloque, int idEnvio)
        {
            List<ModificacionBloque> modificacionesBloque;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_ModificacionBloque_Get_sp", DBNull.Value, idBloque, DBNull.Value, idEnvio))
            {
                modificacionesBloque = (List<ModificacionBloque>)_modificacionBloqueAdapter.Execute(reader, ModificacionBloqueMappings);
            }

            modificacionesBloque.ForEach(mb => mb.SetUnModified());
            return modificacionesBloque;
        }

        /// <summary>
        /// Obtiene los materiales extracurriculares del envio
        /// </summary>
        /// <param name="idPrograma">Id del Programa</param>
        /// <param name="idModulo">Id del Modulo</param>
        /// <returns>Materialx Extracurricular correspondientes al Programa y Modulo</returns>
        public MaterialExtracurricularSincroCampus GetMaterialExtracurricularPorModulo(int idPrograma, int idModulo)
        {
            MaterialExtracurricularSincroCampus material;
            var db = DatabaseFactory.CreateDatabase();

            using (var reader = db.ExecuteReader("Envio_SincroCampus_MaterialExtracurricular_Get_sp", idPrograma, idModulo))
            {
                material = (MaterialExtracurricularSincroCampus)_materialExtraAdapter.ExecuteOne(reader, MaterialExtracurricularMappings);
            }

            
            return material;
        }

        #region Métodos Privados
        private static void InitMappings()
        {
            var envioMappings = new PropertyMappingCollection
            {
                {"IdEnvio", "IdEnvio"},
                {"Edicion", "Edicion"},
                {"IdPrograma", "IdPrograma"},
                {"Programa", "Programa"},
                {"IdModulo", "IdModulo"},
                {"Modulo", "Modulo"},
                {"IdMateria", "IdMateria"},
                {"Materia", "Materia"},
                {"IdEstado", "IdEstado"},
                {"IdLineaPrograma", "IdLineaPrograma"},
                {"LineaPrograma", "LineaPrograma"},
                {"IdTipoPrograma", "IdTipoPrograma"},
                {"TipoPrograma", "TipoPrograma"},
                {"VersionCarpeta", "VersionCarpeta"},
                {"UrlAulaVirtual", "UrlAulaVirtual"},
                {"PasswordAulaVirtual", "PasswordAulaVirtual"}
            };

            var bloqueMappings = new PropertyMappingCollection
            {
                {"IdEnvio", "IdEnvio"},
                {"IdBloque", "IdBloque"},
                {"IdSiplac", "IdSiplac"},
                {"Titulo", "Titulo"},
                {"Materia", "Materia"},
                {"Area", "Area"},
                {"Turno", "Turno"},
                {"Fecha", "Fecha"},
                {"Aula", "Aula"},
                {"Horario", "Horario"},
                {"VersionCarpeta", "VersionCarpeta"},
                {"GestionDeCambioPendiente", "GestionDeCambioPendiente"},
                {"GestionDeCambioBloquePendiente", "GestionDeCambioBloquePendiente"},
                {"CantidadMateriales", "CantidadMateriales"},
                {"PesoTotal", "PesoTotal"},
                {"MaterialesEliminados", "MaterialesEliminados"},
                {"Equipo", "Equipo"}
            };

            var actividadMappings = new PropertyMappingCollection
            {
                {"IdActividad", "IdActividad"},
                {"Horario", "Horario"},
                {"Titulo", "Titulo"},
                {"EsNueva", "EsNueva"}
            };

            var profesorMappings = new PropertyMappingCollection
            {
                {"IdProfesor", "IdProfesor"},
                {"IdSiplac", "IdSiplac"},
                {"Nombre", "Nombre"},
                {"Apellido", "Apellido"},
                {"Titulo", "Titulo"},
                {"EsNuevo", "EsNuevo"},
                {"Dedicacion", "Dedicacion"}
            };

            var materialMappings = new PropertyMappingCollection
            {
                {"IdMaterial", "IdMaterial"},
                {"IdSiplac", "IdSiplac"},
                {"Titulo", "Titulo"},
                {"Codigo", "Codigo"},
                {"Peso", "Peso"},
                {"Tipo", "Tipo"},
                {"Origen", "Origen"},
                {"Eliminado", "Eliminado"},
                {"Agregado", "Agregado"},
                {"LinkSingleClick", "LinkSingleClick"},
                {"GestionDeCambioPendiente", "GestionDeCambioPendiente"},
                {"EnCarpeta", "EnCarpeta"},
                {"Comentario", "Comentario"}
            };

            var modificacionBloqueMappings = new PropertyMappingCollection
            {
                {"IdCambio", "IdCambio"},
                {"TipoCambio", "TipoCambio"},
                {"IdBloque", "IdBloque"},
                {"IdSiplac", "IdSiplac"},
                {"IdEnvio", "IdEnvio"},
                {"Fecha", "Fecha"}
            };

            var materiaMappings = new PropertyMappingCollection
            {
                {"Materia", "Materia"},
                {"Area", "Area"}
            };

            var materialExtracuricularMappings = new PropertyMappingCollection
            {
                {"IdEnvio", "IdEnvio"},
                {"Nombre", "Nombre"},
                {"ReferenciaAlDocumento", "ReferenciaAlDocumento"},
                {"IdPrograma", "IdPrograma"},
                {"IdModulo", "IdModulo"}
            };

            EnvioMappings = envioMappings;
            BloqueMappings = bloqueMappings;
            ActividadMappings = actividadMappings;
            ProfesorMappings = profesorMappings;
            MaterialMappings = materialMappings;
            ModificacionBloqueMappings = modificacionBloqueMappings;
            MateriaMappings = materiaMappings;
            MaterialExtracurricularMappings = materialExtracuricularMappings;
        }
        #endregion
    }
}
