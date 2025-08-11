using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using QServices.ComponentLibrary.Collections.Adapters;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;

namespace Lumini.DataAccess.Envios
{
    public class EnvioFrontEndDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Option> _adapter = new EntityAdapter<Option>();

        private static PropertyMappingCollection MappingPrograma()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "IdPrograma");
            mappings.Add("Valor", "Programa");
            mappings.Add("Edicion", "Edicion");
            return mappings;
        }

        private static PropertyMappingCollection MappingModulo()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "IdModulo");
            mappings.Add("Valor", "Modulo");
            return mappings;
        }

        private static PropertyMappingCollection MappingMateria()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "IdMateria");
            mappings.Add("Valor", "Materia");
            mappings.Add("Edicion", "Edicion");
            return mappings;
        }

        public List<Option> GetProgramas(Destinatario destinatario)
        {
            List<Option> opciones;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_FiltrosFrontEnd",  destinatario.ADNickName, DBNull.Value, DBNull.Value, DBNull.Value))
            {
                opciones = (List<Option>)this._adapter.Execute(reader, MappingPrograma());
            }
            return opciones;
        }

        public List<Option> GetModulos(Destinatario destinatario, int idPrograma)
        {
            List<Option> opciones;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_FiltrosModulosFrontEnd", destinatario.ADNickName, idPrograma))
            {
                opciones = (List<Option>)this._adapter.Execute(reader, MappingModulo());
            }
            return opciones;
        }

        public List<Option> GetMaterias(Destinatario destinatario, int idPrograma, int idModulo)
        {
            List<Option> opciones;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_FiltrosFrontEnd", destinatario.ADNickName, idPrograma, idModulo, DBNull.Value))
            {
                opciones = (List<Option>)this._adapter.Execute(reader, MappingMateria());
            }
            return opciones;
        }

        public List<Option> GetProgramasEnCalidad(Destinatario destinatario)
        {
            List<Option> opciones;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_FiltrosFrontEndEnCalidad_sp", destinatario.ADNickName, DBNull.Value, DBNull.Value, DBNull.Value))
            {
                opciones = (List<Option>)this._adapter.Execute(reader, MappingPrograma());
            }
            return opciones;
        }

        public List<Option> GetModulosEnCalidad(Destinatario destinatario, int idPrograma)
        {
            List<Option> opciones;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_FiltrosModulosFrontEndEnCalidad", destinatario.ADNickName, idPrograma))
            {
                opciones = (List<Option>)this._adapter.Execute(reader, MappingModulo());
            }
            return opciones;
        }

        public List<Option> GetMateriasEnCalidad(Destinatario destinatario, int idPrograma, int idModulo)
        {
            List<Option> opciones;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Get_FiltrosFrontEndEnCalidad_sp", destinatario.ADNickName, idPrograma, idModulo, DBNull.Value))
            {
                opciones = (List<Option>)this._adapter.Execute(reader, MappingMateria());
            }
            return opciones;
        }
    }
}
