using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    /// <summary>
    /// Acceso a datos para la entidad MaterialAcademico_ListaPrecio
    /// </summary>
    public class MaterialAcademicoListaPrecioDataAccess : DataAccessComponent 
    {
        private EntityAdapter<MaterialAcademico_ListaPrecios> _adapter = new EntityAdapter<MaterialAcademico_ListaPrecios>();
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
            mappings.Add("IdMaterialAcademico", "id_MaterialAcademico");
            mappings.Add("IdTipoUsuario", "id_TipoUsuario");
            mappings.Add("Porcentaje", "porcentaje");

            return mappings;
        }

        /// <summary>
        /// Retorna la entidad MaterialAcademico_ListaPrecio Correspondiente al id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public MaterialAcademico_ListaPrecios Get(int id)
        {
            MaterialAcademico_ListaPrecios _entity;
            Database _db = DatabaseFactory.CreateDatabase();
            using(IDataReader reader =_db.ExecuteReader("MaterialAcademico_ListaPrecio_Get_Sp",id))
            {
                _entity = this._adapter.ExecuteOne(reader, _mappings);
            }

            return _entity;
        }

        /// <summary>
        /// Retorna la lista de MaterialAcademico_listaPrecio por idMaterial y idTipoUsuario
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <param name="idTipoUsuario"></param>
        /// <returns></returns>
        public IList<MaterialAcademico_ListaPrecios> GetListByMaterialAcademicoAndTipoUsuario(int idMaterialAcademico, int idTipoUsuario)
        {
            List<MaterialAcademico_ListaPrecios> _lEntity = new List<MaterialAcademico_ListaPrecios>();
            Database _db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = _db.ExecuteReader("MaterialAcademico_ListaPrecio_Get_Material_TipoUsuario_SP", idMaterialAcademico, idTipoUsuario))
            {
                _lEntity = (List<MaterialAcademico_ListaPrecios>)this._adapter.Execute(reader, _mappings);
            }

            return _lEntity;
        }

        /// <summary>
        /// Retorna el listado de MaterialAcademico_ListaPrecio
        /// </summary>
        /// <returns></returns>
        public List<MaterialAcademico_ListaPrecios> GetList()
        {
            List<MaterialAcademico_ListaPrecios> _lEntity = new List<MaterialAcademico_ListaPrecios>();
            Database _db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = _db.ExecuteReader("MaterialAcademico_ListaPrecio_Sel_Sp"))
            {
                _lEntity = (List<MaterialAcademico_ListaPrecios>) this._adapter.Execute(reader, _mappings);
            }

            return _lEntity;
        }

        /// <summary>
        /// Retorna el dataSet de MaterialAcademico_ListaPrecio
        /// </summary>
        /// <returns></returns>
        public DataSet GetDataSet()
        {
            Database _db = DatabaseFactory.CreateDatabase();
            return _db.ExecuteDataSet("MaterialAcademico_ListaPrecio_Sel_Sp");
        }

        /// <summary>
        /// Elimina la entidad persistente
        /// </summary>
        /// <param name="entity"></param>
        public void Delete(MaterialAcademico_ListaPrecios entity)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("MaterialAcademico_ListaPrecio_Del_Sp", entity.Id);
        }

        /// <summary>
        /// Actuliza la entidad persistente
        /// </summary>
        /// <param name="entity"></param>
        public void Update(MaterialAcademico_ListaPrecios entity)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("MaterialAcademico_ListaPrecio_Upd_Sp", entity.Id, entity.IdMaterialAcademico, entity.IdTipoUsuario, entity.Porcentaje);
        }

        /// <summary>
        /// Persiste la entidad
        /// </summary>
        /// <param name="entity"></param>
        public void Insert(MaterialAcademico_ListaPrecios entity)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataTable _dt = _db.ExecuteDataSet("MaterialAcademico_ListaPrecio_Ins_Sp", entity.IdMaterialAcademico, entity.IdTipoUsuario, entity.Porcentaje).Tables[0];

            if (_dt.Rows.Count > 0)
                entity.Id = int.Parse(_dt.Rows[0][0].ToString());
        }
    }
}
