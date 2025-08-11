using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Data.Common;

namespace Lumini.DataAccess.Envios
{
    public class BloqueFrontEndDataAccess
    {
        private EntityAdapter<BloqueFrontEnd> _adapter = new EntityAdapter<BloqueFrontEnd>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("VersionCarpeta", "VersionCarpeta");
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("Materia", "Materia");
            mappings.Add("Turno", "Turno");
            mappings.Add("Fecha", "Fecha");
            mappings.Add("Aula", "Aula");
            mappings.Add("Horario", "Horario");
            mappings.Add("GestionDeCambioPendiente", "GestionDeCambioPendiente");
            mappings.Add("GestionDeCambioBloquePendiente", "GestionDeCambioBloquePendiente");
            mappings.Add("CantidadMateriales", "CantidadMateriales");
            mappings.Add("PesoTotal", "PesoTotal");
            mappings.Add("MaterialesEliminados", "MaterialesEliminados");
            mappings.Add("Equipo", "Equipo");

            return mappings;
        }

        public List<BloqueFrontEnd> GetList(int idPrograma, int idModulo, int idmateria, DateTime fechaIni, DateTime fechaFin)
        {
            return GetList(idPrograma, idModulo, idmateria, fechaIni, fechaFin, null);
        }

        public List<BloqueFrontEnd> GetList(int idPrograma, int idModulo, int idmateria, int idBloque)
        {
            return GetList(idPrograma, idModulo, idmateria, null, null, idBloque);
        }

        public List<BloqueFrontEnd> GetList(int idPrograma, int idModulo, int idmateria)
        {
            return GetList(idPrograma, idModulo, idmateria, null, null, null);
        }

        private List<BloqueFrontEnd> GetList(int idPrograma, int idModulo, int idmateria, DateTime? fechaIni, DateTime? fechaFin,int? idBloque)
        {
            List<BloqueFrontEnd> bloqueFrontEnds;
            Database db = DatabaseFactory.CreateDatabase();


            using (IDataReader reader = db.ExecuteReader("Envio_BloqueFrontEnd_Get_sp", idPrograma, idModulo, idmateria,
                  fechaIni == null ? (object)DBNull.Value : fechaIni,
                 fechaFin == null ? (object)DBNull.Value : fechaFin,
                 (object)idBloque ?? DBNull.Value ))
            {
                bloqueFrontEnds = (List<BloqueFrontEnd>)this._adapter.Execute(reader, _mappings);
            }

            return bloqueFrontEnds;
        }

        public string GetAreaBloque(int idBloque)
        {
            var db = DatabaseFactory.CreateDatabase();
            var area = string.Empty;
            using (var reader = db.ExecuteReader("Envio_AreaBloque_Get_sp", idBloque))
            {
                if (reader.Read())
                    area = reader["Area"].ToString();
            }

            return area;
        }

        public void GetFechasBloques(int idPrograma, int idModulo, int idMateria, ref DateTime fechaPrimerBloque, ref DateTime fechaUltimoBloque, ref string materialExtracurricular, ref string linkOneDrive)
        {
            Database db = DatabaseFactory.CreateDatabase();
            DbCommand dbCommand = db.GetStoredProcCommand("Envio_BloqueFrontEndFechas_Get_sp");

            //input parameters
            db.AddInParameter(dbCommand, "@IdPrograma", DbType.Int32, idPrograma);
            db.AddInParameter(dbCommand, "@IdModulo", DbType.Int32, idModulo);
            db.AddInParameter(dbCommand, "@IdMateria", DbType.Int32, idMateria);
            //Out parameters
            db.AddOutParameter(dbCommand, "@fechaPrimerBloque", DbType.DateTime, 8);
            db.AddOutParameter(dbCommand, "@fechaUltimoBloque", DbType.DateTime, 8);
            db.AddOutParameter(dbCommand, "@materialExtracurricular", DbType.String, 200);
            db.AddOutParameter(dbCommand, "@linkOneDrive", DbType.String, 500);

            db.ExecuteNonQuery(dbCommand);

            DateTime.TryParse(db.GetParameterValue(dbCommand, "@fechaPrimerBloque").ToString(), out fechaPrimerBloque);
            DateTime.TryParse(db.GetParameterValue(dbCommand, "@fechaUltimoBloque").ToString(), out fechaUltimoBloque);
            materialExtracurricular = Convert.ToString(db.GetParameterValue(dbCommand, "@materialExtracurricular"));
            linkOneDrive = Convert.ToString(db.GetParameterValue(dbCommand, "@linkOneDrive"));
        }

    }
}
