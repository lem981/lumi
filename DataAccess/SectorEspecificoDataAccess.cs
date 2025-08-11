using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad SectorEspecifico
	/// </summary>
	public class SectorEspecificoDataAccess : DataAccessComponent
	{
		private EntityAdapter<SectorEspecifico> _adapter = new EntityAdapter<SectorEspecifico>();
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
			mappings.Add("DescripcionSector","DescripcionSector");
			mappings.Add("DescripcionDetallada","DescripcionDetallada");
			mappings.Add("Codigo","Codigo");
			mappings.Add("Ts","ts");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="SectorEspecifico"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="SectorEspecifico" /></param>
		/// <returns>Un objeto <see cref="SectorEspecifico"/>.</returns>
		public SectorEspecifico Get (int id)
		{
			SectorEspecifico sectorEspecifico;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("SectorEspecifico_Get_sp", id))
			{
				 sectorEspecifico = this._adapter.ExecuteOne(reader, _mappings);
			}
			return sectorEspecifico;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as SectorEspecifico.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<SectorEspecifico> List()
		{
			ICollection<SectorEspecifico> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("SectorEspecifico_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as SectorEspecifico.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<SectorEspecifico> GetList()
		{
			List<SectorEspecifico> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("SectorEspecifico_Sel_sp"))
			{
				objects = (List<SectorEspecifico>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as SectorEspecifico.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<SectorEspecifico> GetList(string value, string text)
		{
			List<SectorEspecifico> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("SectorEspecifico_Sel_sp"))
			{
				objects = (List<SectorEspecifico>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(SectorEspecifico), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as SectorEspecifico.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("SectorEspecifico_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="SectorEspecifico"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="sectorEspecifico">El objeto <see cref="SectorEspecifico"/> a insertar.</param>
		public void Insert(SectorEspecifico sectorEspecifico)
		{
			if(sectorEspecifico == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("SectorEspecifico_Ins_sp", sectorEspecifico.DescripcionSector,sectorEspecifico.DescripcionDetallada,sectorEspecifico.Codigo,sectorEspecifico.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="SectorEspecifico"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="sectorEspecifico">El objeto <see cref="SectorEspecifico"/> a actualizar.</param>
		public int Update(SectorEspecifico sectorEspecifico)
		{
			if(sectorEspecifico == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("SectorEspecifico_Upd_sp", sectorEspecifico.Id,sectorEspecifico.DescripcionSector,sectorEspecifico.DescripcionDetallada,sectorEspecifico.Codigo,sectorEspecifico.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="SectorEspecifico"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="SectorEspecifico" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("SectorEspecifico_Del_sp", id));
		}
	}
}