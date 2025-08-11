using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad TipoCambio
	/// </summary>
	public class TipoCambioDataAccess : DataAccessComponent
	{
		private EntityAdapter<TipoCambio> _adapter = new EntityAdapter<TipoCambio>();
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
			mappings.Add("Fecha","Fecha");
			mappings.Add("Paridad","Paridad");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="TipoCambio"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoCambio" /></param>
		/// <returns>Un objeto <see cref="TipoCambio"/>.</returns>
		public TipoCambio Get (int id)
		{
			TipoCambio tipoCambio;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoCambio_Get_sp", id))
			{
				 tipoCambio = this._adapter.ExecuteOne(reader, _mappings);
			}
			return tipoCambio;
		}

        /// <summary>
        /// Retorno el tipo de cambio para una fecha determinada
        /// </summary>
        /// <param name="fecha"></param>
        /// <returns></returns>
        public TipoCambio GetTipoCambioByFecha(DateTime fecha)
        {
            TipoCambio tipoCambio = new TipoCambio();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("TipoCambio_Get_ByFecha_sp", fecha))
            {
                tipoCambio = this._adapter.ExecuteOne(reader, _mappings);
            }
            return tipoCambio;
        }
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoCambio.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoCambio> List()
		{
			ICollection<TipoCambio> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoCambio_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoCambio.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoCambio> GetList()
		{
			List<TipoCambio> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoCambio_Sel_sp"))
			{
				objects = (List<TipoCambio>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoCambio.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoCambio> GetList(string value, string text)
		{
			List<TipoCambio> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoCambio_Sel_sp"))
			{
				objects = (List<TipoCambio>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(TipoCambio), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoCambio.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("TipoCambio_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoCambio"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoCambio">El objeto <see cref="TipoCambio"/> a insertar.</param>
		public void Insert(TipoCambio tipoCambio)
        {
            try
            {
                if (tipoCambio == null)
                    throw new ArgumentException(this.ToString());

                Database db = DatabaseFactory.CreateDatabase();
                db.ExecuteScalar("TipoCambio_Ins_sp", tipoCambio.Fecha, tipoCambio.Paridad);
            }
            catch (System.Data.SqlClient.SqlException sqlex)
            {
                if (sqlex.Number.Equals(2627))
                {
                    Exception _ex = new Exception("");
                    _ex.Source = "Lumini";
                    throw _ex;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoCambio"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoCambio">El objeto <see cref="TipoCambio"/> a actualizar.</param>
		public int Update(TipoCambio tipoCambio)
		{
			if(tipoCambio == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoCambio_Upd_sp", tipoCambio.Id,tipoCambio.Fecha,tipoCambio.Paridad));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoCambio"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoCambio" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoCambio_Del_sp", id));
		}
	}
}