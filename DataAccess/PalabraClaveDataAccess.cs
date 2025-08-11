using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad PalabraClave
	/// </summary>
	public class PalabraClaveDataAccess : DataAccessComponent
	{
		private EntityAdapter<PalabraClave> _adapter = new EntityAdapter<PalabraClave>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","Id");
			mappings.Add("Descripcion","Descripcion");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="PalabraClave"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="PalabraClave" /></param>
		/// <returns>Un objeto <see cref="PalabraClave"/>.</returns>
		public PalabraClave Get (int id)
		{
			PalabraClave palabraClave;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PalabraClave_Get_sp", id))
			{
				 palabraClave = this._adapter.ExecuteOne(reader, _mappings);
			}
			return palabraClave;
		}

        /// <summary>
        /// Retorna un objeto <see cref="PalabraClave"/>, segun su descripcion.
        /// </summary>
        /// <param name="descripcion">La descripción del objeto <see cref="PalabraClave"/></param>
        /// <returns>Un objeto <see cref="PalabraClave"/>.</returns>
        public PalabraClave Get (string descripcion)
        {
            PalabraClave palabraClave;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("PalabraClave_GetIdByDescripcion", descripcion))
            {
                palabraClave = this._adapter.ExecuteOne(reader, _mappings);
            }
            return palabraClave;
        }
		
        /// <summary>
        /// Retorna las palabras claves relacionados al material academico
        /// </summary>
        /// <param name="id_MaterialAcademico"></param>
        /// <returns></returns>
		public List<PalabraClave> GetByMaterialAcademico(int id_MaterialAcademico)
		{
			List<PalabraClave> objects;
			Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("PalabraClave_ByMeterialAcademico_Sel_sp",id_MaterialAcademico))
			{
				objects = (List<PalabraClave>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}


		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PalabraClave.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<PalabraClave> List()
		{
			ICollection<PalabraClave> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PalabraClave_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PalabraClave.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<PalabraClave> GetList()
		{
			List<PalabraClave> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PalabraClave_Sel_sp"))
			{
				objects = (List<PalabraClave>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as PalabraClave.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<PalabraClave> GetList(string value, string text)
		{
			List<PalabraClave> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("PalabraClave_Sel_sp"))
			{
				objects = (List<PalabraClave>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(PalabraClave), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as PalabraClave.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("PalabraClave_Sel_sp");
			return(ds);
		}

        /// <summary>
        /// Retorno el datatable Region según la descripción indicada
        /// </summary>
        /// <param name="descripcion"></param>
        /// <returns></returns>
        public DataTable GetDataTable(string descripcion)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("PalabraClave_ByDescripcion_Sel_sp", descripcion).Tables[0];
        }



		/// <summary>
		/// Inserta un objeto <see cref="PalabraClave"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="palabraClave">El objeto <see cref="PalabraClave"/> a insertar.</param>
		public void Insert(PalabraClave palabraClave)
		{
			if(palabraClave == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			//db.ExecuteScalar("PalabraClave_Ins_sp", palabraClave.Descripcion,palabraClave.Ts);
            db.ExecuteScalar("PalabraClave_Ins_sp", palabraClave.Descripcion);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="PalabraClave"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="palabraClave">El objeto <see cref="PalabraClave"/> a actualizar.</param>
		public int Update(PalabraClave palabraClave)
		{
			if(palabraClave == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("PalabraClave_Upd_sp", palabraClave.Id,palabraClave.Descripcion,palabraClave.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="PalabraClave"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="PalabraClave" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("PalabraClave_Del_sp", id));
		}
	}
}