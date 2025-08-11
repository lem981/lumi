using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Funcion
	/// </summary>
	public class FuncionDataAccess : DataAccessComponent
	{
		private EntityAdapter<Funcion> _adapter = new EntityAdapter<Funcion>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","Funcion_ID");
			mappings.Add("Nombre","Funcion_Nombre");
			mappings.Add("Referencia","Funcion_Referencia");
			mappings.Add("PadreId","Funcion_Padre_ID");
			mappings.Add("EsMenu","Funcion_EsMenu");
			mappings.Add("NivelMenu","Funcion_Nivel_Menu");
            mappings.Add("Orden", "Funcion_Orden");
			mappings.Add("TS","TS");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Funcion"/>, segun su primary key.
		/// </summary>
		/// <param name="iD">El Id del objeto <see cref="Funcion" /></param>
		/// <returns>Un objeto <see cref="Funcion"/>.</returns>
		public Funcion Get (int iD)
		{
			Funcion funcion;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Funcion_Get_sp", iD))
			{
				 funcion = this._adapter.ExecuteOne(reader, _mappings);
			}
			return funcion;
		}

        public DataTable FuncionGetByRol(int rolId)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Funcion_GetByRol_sp", rolId).Tables[0];
        }

		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Funcion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Funcion> List()
		{
			ICollection<Funcion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Funcion_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Funcion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Funcion> GetList()
		{
			List<Funcion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Funcion_Sel_sp"))
			{
				objects = (List<Funcion>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Funcion.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Funcion> GetList(string value, string text)
		{
			List<Funcion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Funcion_Sel_sp"))
			{
				objects = (List<Funcion>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Funcion), value, text);
			}
			return objects;
		}

        /// <summary>
        /// Retorno las funciones para una funcion de refernecia
        /// </summary>
        /// <param name="funcionReferencia"></param>
        /// <param name="userGroup"></param>
        /// <returns></returns>
        public List<Funcion> GetListByRol_Funcion(string funcionReferencia,string userGroup)
        {
            List<Funcion> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Funcion_GetByRol_Funcion_sp", userGroup, funcionReferencia))
            {
                objects = (List<Funcion>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Funcion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Funcion_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Funcion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="funcion">El objeto <see cref="Funcion"/> a insertar.</param>
		public void Insert(Funcion funcion)
		{
			if(funcion == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Funcion_Ins_sp", funcion.Id,funcion.Nombre,funcion.Referencia,funcion.PadreId,funcion.EsMenu,funcion.NivelMenu,funcion.TS);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Funcion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="funcion">El objeto <see cref="Funcion"/> a actualizar.</param>
		public int Update(Funcion funcion)
		{
			if(funcion == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Funcion_Upd_sp", funcion.Id,funcion.Nombre,funcion.Referencia,funcion.PadreId,funcion.EsMenu,funcion.NivelMenu,funcion.TS));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Funcion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="iD">El Id del objeto <see cref="Funcion" /></param>
		public int Delete (int iD)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Funcion_Del_sp", iD));
		}
	}
}