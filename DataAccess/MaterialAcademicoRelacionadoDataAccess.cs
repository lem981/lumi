using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad MaterialAcademicoRelacionado
	/// </summary>
	public class MaterialAcademicoRelacionadoDataAccess : DataAccessComponent
	{
		private EntityAdapter<MaterialAcademicoRelacionado> _adapter = new EntityAdapter<MaterialAcademicoRelacionado>();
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
			mappings.Add("IdMaterialAcademicoPrincipal","Id_MaterialAcademicoPrincipal");
			mappings.Add("IdMAterialAcademicoRelacion","Id_MAterialAcademicoRelacion");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="MaterialAcademicoRelacionado"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="MaterialAcademicoRelacionado" /></param>
		/// <returns>Un objeto <see cref="MaterialAcademicoRelacionado"/>.</returns>
		public MaterialAcademicoRelacionado Get (int id)
		{
			MaterialAcademicoRelacionado materialAcademicoRelacionado;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademicoRelacionado_Get_sp", id))
			{
				 materialAcademicoRelacionado = this._adapter.ExecuteOne(reader, _mappings);
			}
			return materialAcademicoRelacionado;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as MaterialAcademicoRelacionado.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<MaterialAcademicoRelacionado> List()
		{
			ICollection<MaterialAcademicoRelacionado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademicoRelacionado_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoRelacionado.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoRelacionado> GetList()
		{
			List<MaterialAcademicoRelacionado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademicoRelacionado_Sel_sp"))
			{
				objects = (List<MaterialAcademicoRelacionado>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoRelacionado.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoRelacionado> GetList(string value, string text)
		{
			List<MaterialAcademicoRelacionado> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademicoRelacionado_Sel_sp"))
			{
				objects = (List<MaterialAcademicoRelacionado>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(MaterialAcademicoRelacionado), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as MaterialAcademicoRelacionado.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("MaterialAcademicoRelacionado_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="MaterialAcademicoRelacionado"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoRelacionado">El objeto <see cref="MaterialAcademicoRelacionado"/> a insertar.</param>
		public void Insert(MaterialAcademicoRelacionado materialAcademicoRelacionado)
		{
			if(materialAcademicoRelacionado == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("MaterialAcademicoRelacionado_Ins_sp", materialAcademicoRelacionado.Id,materialAcademicoRelacionado.IdMaterialAcademicoPrincipal,materialAcademicoRelacionado.IdMAterialAcademicoRelacion);
		}

        /// <summary>
        /// Asigno o desasigno los materiales
        /// </summary>
        /// <param name="idMaterialAcademicoPrincipal"></param>
        /// <param name="idsMaterialesRelacionados"></param>
        public void Save(object idMaterialAcademicoPrincipal, object idsMaterialesRelacionados)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("MaterialAcademicoRelacionado_save_sp", (int)idMaterialAcademicoPrincipal, idsMaterialesRelacionados.ToString());
        }
		
		/// <summary>
		/// Actualiza un objeto <see cref="MaterialAcademicoRelacionado"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoRelacionado">El objeto <see cref="MaterialAcademicoRelacionado"/> a actualizar.</param>
		public int Update(MaterialAcademicoRelacionado materialAcademicoRelacionado)
		{
			if(materialAcademicoRelacionado == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("MaterialAcademicoRelacionado_Upd_sp", materialAcademicoRelacionado.Id,materialAcademicoRelacionado.IdMaterialAcademicoPrincipal,materialAcademicoRelacionado.IdMAterialAcademicoRelacion));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="MaterialAcademicoRelacionado"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="MaterialAcademicoRelacionado" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("MaterialAcademicoRelacionado_Del_sp", id));
		}
	}
}