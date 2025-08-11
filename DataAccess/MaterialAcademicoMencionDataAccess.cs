using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad MaterialAcademicoMencion
	/// </summary>
	public class MaterialAcademicoMencionDataAccess : DataAccessComponent
	{
		private EntityAdapter<MaterialAcademicoMencion> _adapter = new EntityAdapter<MaterialAcademicoMencion>();
		private static PropertyMappingCollection _mappings = InitMappings();
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("IdMaterialAcademico","Id_MaterialAcademico");
			mappings.Add("IdPersona","Id_Persona");
			mappings.Add("IdMencion","Id_Mencion");
			mappings.Add("Fecha","Fecha");
			mappings.Add("ContratoFirmadoCheckProf","ContratoFirmadoCheckProf");
			mappings.Add("Observaciones","Observaciones");
			mappings.Add("ContratoFirmadoCheckPI","ContratoFirmadoCheckPI");
			mappings.Add("Orden","Orden");
            mappings.Add("Id_Dear", "id_Dear");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="MaterialAcademicoMencion"/>, segun su primary key.
		/// </summary>
		/// <param name="idMaterialAcademico">El IdMaterialAcademico del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idPersona">El IdPersona del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idMencion">El IdMencion del objeto <see cref="MaterialAcademicoMencion" /></param>
		/// <returns>Un objeto <see cref="MaterialAcademicoMencion"/>.</returns>
		public MaterialAcademicoMencion Get (int idMaterialAcademico,int idPersona,int idMencion)
		{
			MaterialAcademicoMencion materialAcademicoMencion;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademico_Mencion_Get_sp", idMaterialAcademico,idPersona,idMencion))
			{
				 materialAcademicoMencion = this._adapter.ExecuteOne(reader, _mappings);
			}
			return materialAcademicoMencion;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as MaterialAcademicoMencion.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<MaterialAcademicoMencion> List()
		{
			ICollection<MaterialAcademicoMencion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademico_Mencion_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoMencion.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoMencion> GetList()
		{
			List<MaterialAcademicoMencion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademico_Mencion_Sel_sp"))
			{
				objects = (List<MaterialAcademicoMencion>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as MaterialAcademicoMencion.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<MaterialAcademicoMencion> GetList(string value, string text)
		{
			List<MaterialAcademicoMencion> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("MaterialAcademico_Mencion_Sel_sp"))
			{
				objects = (List<MaterialAcademicoMencion>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(MaterialAcademicoMencion), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as MaterialAcademicoMencion.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("MaterialAcademico_Mencion_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="MaterialAcademicoMencion"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoMencion">El objeto <see cref="MaterialAcademicoMencion"/> a insertar.</param>
		public void Insert(MaterialAcademicoMencion materialAcademicoMencion)
		{
			if(materialAcademicoMencion == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("MaterialAcademico_Mencion_Ins_sp", materialAcademicoMencion.IdMaterialAcademico,materialAcademicoMencion.IdPersona,materialAcademicoMencion.IdMencion,materialAcademicoMencion.Fecha,materialAcademicoMencion.ContratoFirmadoCheckProf,materialAcademicoMencion.Observaciones,materialAcademicoMencion.ContratoFirmadoCheckPI,materialAcademicoMencion.Orden,materialAcademicoMencion.Id_Dear);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="MaterialAcademicoMencion"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="materialAcademicoMencion">El objeto <see cref="MaterialAcademicoMencion"/> a actualizar.</param>
		public int Update(MaterialAcademicoMencion materialAcademicoMencion)
		{
			if(materialAcademicoMencion == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("MaterialAcademico_Mencion_Upd_sp", materialAcademicoMencion.IdMaterialAcademico,materialAcademicoMencion.IdPersona,materialAcademicoMencion.IdMencion,materialAcademicoMencion.Fecha,materialAcademicoMencion.ContratoFirmadoCheckProf,materialAcademicoMencion.Observaciones,materialAcademicoMencion.ContratoFirmadoCheckPI,materialAcademicoMencion.Orden));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="MaterialAcademicoMencion"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="idMaterialAcademico">El IdMaterialAcademico del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idPersona">El IdPersona del objeto <see cref="MaterialAcademicoMencion" /></param>/// <param name="idMencion">El IdMencion del objeto <see cref="MaterialAcademicoMencion" /></param>
		public int Delete (int idMaterialAcademico,int idPersona,int idMencion)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("MaterialAcademico_Mencion_Del_sp", idMaterialAcademico,idPersona,idMencion));
		}
	}
}