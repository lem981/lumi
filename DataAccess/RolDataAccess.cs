using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Rol
	/// </summary>
	public class RolDataAccess : DataAccessComponent
	{
		private EntityAdapter<Rol> _adapter = new EntityAdapter<Rol>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","Rol_ID");
			mappings.Add("Nombre","Rol_Nombre");
			mappings.Add("TS","TS");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Rol"/>, segun su primary key.
		/// </summary>
		/// <param name="iD">El Id del objeto <see cref="Rol" /></param>
		/// <returns>Un objeto <see cref="Rol"/>.</returns>
		public Rol Get (int iD)
		{
			Rol rol;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Get_sp", iD))
			{
				 rol = this._adapter.ExecuteOne(reader, _mappings);
			}
			return rol;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Rol.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Rol> List()
		{
			ICollection<Rol> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Rol.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Rol> GetList()
		{
			List<Rol> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Sel_sp"))
			{
				objects = (List<Rol>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Rol.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Rol> GetList(string value, string text)
		{
			List<Rol> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Sel_sp"))
			{
				objects = (List<Rol>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Rol), value, text);
			}
			return objects;
		}

        /// <summary>
        /// Retorna el DataSource
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public DataTable GetDataSource(string text)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Rol_ByNombre_sp", text).Tables[0];
        }

        /// <summary>
        /// Retorno la lista según el nombre
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public List<Rol> GetListByNombre(string text)
        {
            List<Rol> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Rol_ByNombre_sp",text))
            {
                objects = (List<Rol>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Rol.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Rol_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Rol"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="rol">El objeto <see cref="Rol"/> a insertar.</param>
		public void Insert(Rol rol)
		{
			if(rol == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			DataSet _ds = db.ExecuteDataSet("Rol_Ins_sp", rol.Nombre);

            if (_ds.Tables[0].Rows.Count == 1)
                rol.Id = int.Parse(_ds.Tables[0].Rows[0][0].ToString());

		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Rol"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="rol">El objeto <see cref="Rol"/> a actualizar.</param>
		public int Update(Rol rol)
		{
			if(rol == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Rol_Upd_sp", rol.Id,rol.Nombre,rol.TS));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Rol"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="iD">El Id del objeto <see cref="Rol" /></param>
		public int Delete (int iD)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Rol_Del_sp", iD));
		}
	}
}