using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    public class DrmManualDocumentosDataAccess  : DataAccessComponent
    {
        private EntityAdapter<DRM_Manual_Documentos> _adapter = new EntityAdapter<DRM_Manual_Documentos>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("Documento", "Documento");
            mappings.Add("FechaCreacion", "FechaCreacion");
            mappings.Add("Descripcion", "Descripcion");

            return mappings;
        }

        /// <summary>
        /// Retorna el objecto DRM_Manual_Documentos correspondiente al id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public DRM_Manual_Documentos Get(int id)
        {
            Database db = DatabaseFactory.CreateDatabase();
            DRM_Manual_Documentos _object;
            using (IDataReader reader = db.ExecuteReader("DRM_Manual_Documentos_Get_sp", id))
            {
                _object = this._adapter.ExecuteOne(reader, _mappings);
            }

            return _object;
        }

        /// <summary>
        /// Retorno el listado de DRM_Manual_Documento
        /// </summary>
        /// <returns></returns>
        public List<DRM_Manual_Documentos> GetList()
        {
            Database db = DatabaseFactory.CreateDatabase();
            List<DRM_Manual_Documentos> _lobject = new List<DRM_Manual_Documentos>();
            using (IDataReader reader = db.ExecuteReader("DRM_Manual_Documentos_Sel_sp"))
            {
                _lobject = (List<DRM_Manual_Documentos>) this._adapter.Execute(reader, _mappings);
            }
            return _lobject;
        }

        /// <summary>
        /// Persiste el objeto en db
        /// </summary>
        /// <param name="drmManualDocumentos"></param>
        public void Insert(DRM_Manual_Documentos drmManualDocumentos)
        {
            Database db = DatabaseFactory.CreateDatabase();
            DataTable _dt = db.ExecuteDataSet("DRM_Manual_Documentos_Ins_sp", drmManualDocumentos.Documento, drmManualDocumentos.Descripcion).Tables[0];
            if(_dt.Rows.Count > 0 )
                drmManualDocumentos.Id = int.Parse(_dt.Rows[0][0].ToString());
        }
    }
}
