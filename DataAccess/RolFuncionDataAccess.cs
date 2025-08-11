using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad RolFuncion
	/// </summary>
	public class RolFuncionDataAccess : DataAccessComponent
	{
		private EntityAdapter<RolFuncion> _adapter = new EntityAdapter<RolFuncion>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","Rol_Funcion_ID");
			mappings.Add("RolId","Rol_ID");
			mappings.Add("FuncionId","Funcion_ID");
			mappings.Add("TS","TS");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="RolFuncion"/>, segun su primary key.
		/// </summary>
		/// <param name="iD">El Id del objeto <see cref="RolFuncion" /></param>
		/// <returns>Un objeto <see cref="RolFuncion"/>.</returns>
		public RolFuncion Get (int iD)
		{
			RolFuncion rolFuncion;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Funcion_Get_sp", iD))
			{
				 rolFuncion = this._adapter.ExecuteOne(reader, _mappings);
			}
			return rolFuncion;
		}
               
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as RolFuncion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<RolFuncion> List()
		{
			ICollection<RolFuncion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Funcion_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as RolFuncion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<RolFuncion> GetList()
		{
			List<RolFuncion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Funcion_Sel_sp"))
			{
				objects = (List<RolFuncion>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as RolFuncion.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<RolFuncion> GetListByRolId(int rolId)
        {
            List<RolFuncion> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Rol_Funcion_GetByRol_sp",rolId))
            {
                objects = (List<RolFuncion>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as RolFuncion.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<RolFuncion> GetList(string value, string text)
		{
			List<RolFuncion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Rol_Funcion_Sel_sp"))
			{
				objects = (List<RolFuncion>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(RolFuncion), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as RolFuncion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Rol_Funcion_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="RolFuncion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="rolFuncion">El objeto <see cref="RolFuncion"/> a insertar.</param>
		public void Insert(RolFuncion rolFuncion)
		{
			if(rolFuncion == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Rol_Funcion_Ins_sp", rolFuncion.RolId,rolFuncion.FuncionId);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="RolFuncion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="rolFuncion">El objeto <see cref="RolFuncion"/> a actualizar.</param>
		public int Update(RolFuncion rolFuncion)
		{
			if(rolFuncion == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Rol_Funcion_Upd_sp", rolFuncion.Id,rolFuncion.RolId,rolFuncion.FuncionId,rolFuncion.TS));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="RolFuncion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="iD">El Id del objeto <see cref="RolFuncion" /></param>
		public int Delete (int iD)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Rol_Funcion_Del_sp", iD));
		}
	}
}