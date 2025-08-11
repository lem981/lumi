using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    public class DearDataAccess : DataAccessComponent
    {
        private EntityAdapter<Dear> _adapter = new EntityAdapter<Dear>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "id");
            mappings.Add("DescripcionEspanol", "descripcionEspanol");
            mappings.Add("DescripcionIngles", "descripcionIngles");
            mappings.Add("DescripcionPortugues", "descripcionPortugues");

            return mappings;
        }

        /// <summary>
        /// Retorna el objeto correspondiente al id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Dear Get(int id)
        {
            Dear _entity;
            Database _db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = _db.ExecuteReader("Dear_Get_Sp", id))
            {
                _entity = this._adapter.ExecuteOne(reader, _mappings);                
            }

            return _entity;
        }

        /// <summary>
        /// Retorna la lista de Objetos
        /// </summary>
        /// <returns></returns>
        public List<Dear> GetList()
        {               
            List<Dear> _lEntity = new List<Dear>();
            Database _db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = _db.ExecuteReader("Dear_Sel_Sp"))
            { 
                _lEntity = (List<Dear>)this._adapter.Execute(reader,_mappings);
            }

            return _lEntity;
        }

        /// <summary>
        /// Persiste el objeto
        /// </summary>
        /// <param name="dear"></param>
        public void Insert(Dear dear)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataTable _dt = _db.ExecuteDataSet("Dear_Ins_Sp", dear.DescripcionEspanol, dear.DescripcionIngles, dear.DescripcionPortugues).Tables[0];

            if (_dt.Rows.Count > 0)
                dear.Id = int.Parse(_dt.Rows[0][0].ToString());
        }

        /// <summary>
        /// Actualiza el objeto persistido
        /// </summary>
        /// <param name="dear"></param>
        public void Update(Dear dear)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Dear_Upd_Sp", dear.Id, dear.DescripcionEspanol, dear.DescripcionIngles, dear.DescripcionPortugues);
        }

        /// <summary>
        /// Elimina el objeto persistido
        /// </summary>
        /// <param name="dear"></param>
        public void Delete(Dear dear)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Dear_Del_Sp", dear.Id);
        }
    }
}
