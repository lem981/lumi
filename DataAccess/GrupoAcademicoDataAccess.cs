using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad GrupoAcademico
	/// </summary>
	public class GrupoAcademicoDataAccess : DataAccessComponent
	{
		private EntityAdapter<GrupoAcademico> _adapter = new EntityAdapter<GrupoAcademico>();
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
		/// Retorna un objeto <see cref="GrupoAcademico"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="GrupoAcademico" /></param>
		/// <returns>Un objeto <see cref="GrupoAcademico"/>.</returns>
		public GrupoAcademico Get (int id)
		{
			GrupoAcademico grupoAcademico;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("GrupoAcademico_Get_sp", id))
			{
				 grupoAcademico = this._adapter.ExecuteOne(reader, _mappings);
			}
			return grupoAcademico;
		}
        
        /// <summary>
        /// Retorno los GruposAcademicos asignados al MaterialAcademico
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <returns></returns>
		public List<GrupoAcademico> GetByMaterialAcademico(int idMaterialAcademico)
		{
			List<GrupoAcademico> objects;
			Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("GrupoAcademico_ByMateiralAcademico_Sel_SP",idMaterialAcademico))
			{
				objects = (List<GrupoAcademico>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as GrupoAcademico.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<GrupoAcademico> List()
		{
			ICollection<GrupoAcademico> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("GrupoAcademico_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as GrupoAcademico.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<GrupoAcademico> GetList()
		{
			List<GrupoAcademico> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("GrupoAcademico_Sel_sp"))
			{
				objects = (List<GrupoAcademico>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as GrupoAcademico.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<GrupoAcademico> GetList(string value, string text)
		{
			List<GrupoAcademico> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("GrupoAcademico_Sel_sp"))
			{
				objects = (List<GrupoAcademico>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(GrupoAcademico), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as GrupoAcademico.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("GrupoAcademico_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="GrupoAcademico"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="grupoAcademico">El objeto <see cref="GrupoAcademico"/> a insertar.</param>
		public void Insert(GrupoAcademico grupoAcademico)
		{
			if(grupoAcademico == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("GrupoAcademico_Ins_sp", grupoAcademico.Descripcion,grupoAcademico.Ts);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="GrupoAcademico"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="grupoAcademico">El objeto <see cref="GrupoAcademico"/> a actualizar.</param>
		public int Update(GrupoAcademico grupoAcademico)
		{
			if(grupoAcademico == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("GrupoAcademico_Upd_sp", grupoAcademico.Id,grupoAcademico.Descripcion,grupoAcademico.Ts));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="GrupoAcademico"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="GrupoAcademico" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("GrupoAcademico_Del_sp", id));
		}
	}
}