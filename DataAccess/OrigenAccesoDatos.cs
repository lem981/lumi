using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad Origen
	/// </summary>
	public class OrigenDataAccess : DataAccessComponent
	{
		private EntityAdapter<Origen> _adapter = new EntityAdapter<Origen>();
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
			mappings.Add("TieneConvenio","TieneConvenio");
			mappings.Add("Descripcion","Descripcion");
			mappings.Add("DescripcionCorta","DescripcionCorta");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Origen"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Origen" /></param>
		/// <returns>Un objeto <see cref="Origen"/>.</returns>
		public Origen Get (int id)
		{
			Origen origen;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Origen_Get_sp", id))
			{
				 origen = this._adapter.ExecuteOne(reader, _mappings);
			}
			return origen;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Origen.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Origen> List()
		{
			ICollection<Origen> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Origen_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Origen.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Origen> GetList()
		{
			List<Origen> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Origen_Sel_sp"))
			{
				objects = (List<Origen>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Origen.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Origen> GetList(string value, string text)
		{
			List<Origen> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Origen_Sel_sp"))
			{
				objects = (List<Origen>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Origen), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Origen.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("Origen_Sel_sp");
			return(ds);
		}

        public DataTable GetDataTable(string text)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("Origen_ByDescripcion_Sel_sp", text).Tables[0];
        }

        /// <summary>
		/// Inserta un objeto <see cref="Origen"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="origen">El objeto <see cref="Origen"/> a insertar.</param>
		public void Insert(Origen origen)
		{
			if(origen == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("Origen_Ins_sp", origen.TieneConvenio,origen.Descripcion,origen.DescripcionCorta);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Origen"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="origen">El objeto <see cref="Origen"/> a actualizar.</param>
		public int Update(Origen origen)
		{
			if(origen == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Origen_Upd_sp", origen.Id,origen.TieneConvenio,origen.Descripcion,origen.DescripcionCorta,origen.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Origen"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Origen" /></param>
		public int Delete (int id)
		{
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Origen_Del_sp", id));
            }
            catch (SqlException ex)
            {
                if (ex.Number == Constantes.SQL_ERROR_FK)
                    throw new Exception(WebConfigEntity.GetValueByKay(KEYs.MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES));
                else
                    throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
	}
}