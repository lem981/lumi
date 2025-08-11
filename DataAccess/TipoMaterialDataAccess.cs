
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad TipoMaterial
	/// </summary>
	public class TipoMaterialDataAccess : DataAccessComponent
	{
		private EntityAdapter<TipoMaterial> _adapter = new EntityAdapter<TipoMaterial>();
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
			mappings.Add("DescripcionCorta","DescripcionCorta");
			mappings.Add("CedeDerechos","CedeDerechos");
			mappings.Add("PiePagina","PiePagina");
			mappings.Add("ISBN","ISBN");
			mappings.Add("MaterialProvisorio","MaterialProvisorio");
			mappings.Add("Publishing","Publishing");
			mappings.Add("SIPLAC","SIPLAC");
			mappings.Add("ExcluyeNovedad","ExcluyeNovedad");
			mappings.Add("DescripcionIngles","DescripcionIngles");
            mappings.Add("DescripcionPortugues", "DescripcionPortugues");
			mappings.Add("Lumini","Lumini");
            mappings.Add("DocOblig", "DocOblig");
            mappings.Add("isGeneroMasculino", "isGeneroMasculino");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="TipoMaterial"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoMaterial" /></param>
		/// <returns>Un objeto <see cref="TipoMaterial"/>.</returns>
		public TipoMaterial Get (int id)
		{
			TipoMaterial tipoMaterial;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoMaterial_Get_sp", id))
			{
				 tipoMaterial = this._adapter.ExecuteOne(reader, _mappings);
			}
			return tipoMaterial;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as TipoMaterial.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<TipoMaterial> List()
		{
			ICollection<TipoMaterial> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoMaterial_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoMaterial.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoMaterial> GetList()
		{
			List<TipoMaterial> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoMaterial_Sel_sp"))
			{
				objects = (List<TipoMaterial>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as TipoMaterial.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<TipoMaterial> GetList(string value, string text)
		{
			List<TipoMaterial> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("TipoMaterial_Sel_sp"))
			{
				objects = (List<TipoMaterial>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(TipoMaterial), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as TipoMaterial.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet(string texto)
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
            ds = db.ExecuteDataSet("TipoMaterial_Grid_Sel_sp", texto);
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="TipoMaterial"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoMaterial">El objeto <see cref="TipoMaterial"/> a insertar.</param>
		public void Insert(TipoMaterial tipoMaterial)
		{
			if(tipoMaterial == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("TipoMaterial_Ins_sp", tipoMaterial.Descripcion,tipoMaterial.DescripcionCorta,tipoMaterial.CedeDerechos,tipoMaterial.PiePagina,tipoMaterial.ISBN,tipoMaterial.MaterialProvisorio,tipoMaterial.Publishing,tipoMaterial.SIPLAC,tipoMaterial.DescripcionIngles,tipoMaterial.Lumini,tipoMaterial.DocOblig,tipoMaterial.ExcluyeNovedad,tipoMaterial.isGeneroMasculino);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="TipoMaterial"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="tipoMaterial">El objeto <see cref="TipoMaterial"/> a actualizar.</param>
		public int Update(TipoMaterial tipoMaterial)
		{
			if(tipoMaterial == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoMaterial_Upd_sp", tipoMaterial.Id,tipoMaterial.Descripcion,tipoMaterial.DescripcionCorta,tipoMaterial.CedeDerechos,tipoMaterial.PiePagina,tipoMaterial.ISBN,tipoMaterial.MaterialProvisorio,tipoMaterial.Publishing,tipoMaterial.SIPLAC,tipoMaterial.DescripcionIngles,tipoMaterial.Lumini,tipoMaterial.DocOblig, tipoMaterial.ExcluyeNovedad, tipoMaterial.isGeneroMasculino));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="TipoMaterial"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="TipoMaterial" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("TipoMaterial_Del_sp", id));
		}
	}
}