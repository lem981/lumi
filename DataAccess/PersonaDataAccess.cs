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
	/// Acceso a datos para la entidad Persona
	/// </summary>
	public class PersonaDataAccess : DataAccessComponent
	{
		private EntityAdapter<Persona> _adapter = new EntityAdapter<Persona>();
		private static PropertyMappingCollection _mappings = InitMappings();
        private const int SQL_ERROR_UK = 2627;
		
		/// <summary>
		/// Inicializa los mappings entre los campos de la base de datos
		/// y las propiedades del objeto.
		/// </summary>
		/// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
		private static PropertyMappingCollection InitMappings()
		{
			PropertyMappingCollection mappings = new PropertyMappingCollection();
			mappings.Add("Id","Id");
			mappings.Add("CUIL","CUIL");
			mappings.Add("PrimerNombre","PrimerNombre");
			mappings.Add("SegundoNombre","SegundoNombre");
			mappings.Add("Apellidos","Apellidos");
            mappings.Add("idTipoDocumento", "id_TipoDocumento");
            mappings.Add("Documento", "Documento");
            mappings.Add("Procedencia", "Procedencia");
            mappings.Add("Email", "Email");
            mappings.Add("SincronismoOk", "SincronismoOk");
            mappings.Add("UsuarioNT", "usuarioNT");
            mappings.Add("Ts", "ts");
            mappings.Add("Academico", "Is_Academico");
            mappings.Add("FechaNacimiento", "FechaNacimiento");
            mappings.Add("Sexo", "Sexo");
            mappings.Add("IdPais", "Id_Pais");
            mappings.Add("Id_Dear", "Id_Dear");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="Persona"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Persona" /></param>
		/// <returns>Un objeto <see cref="Persona"/>.</returns>
		public Persona Get (int id)
		{
			Persona persona;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Persona_Get_sp", id))
			{
				 persona = this._adapter.ExecuteOne(reader, _mappings);
			}
			return persona;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Persona.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Persona> List()
		{
			ICollection<Persona> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Persona_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Persona.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Persona> GetList()
		{
			List<Persona> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Persona_Sel_sp"))
			{
				objects = (List<Persona>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

        /// <summary>
        /// Retorno las personas asignadas al material academico
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <returns></returns>
        public List<Persona> GetByMaterialAcademico(int idMaterialAcademico)
		{
			List<Persona> objects;
			Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Persona_ByMeterialAcademicoDelegado_Sel_sp",idMaterialAcademico))
			{
				objects = (List<Persona>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Persona.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<Persona> GetList(string value, string text)
		{
			List<Persona> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("Persona_Sel_sp"))
			{
				objects = (List<Persona>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(Persona), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Persona.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet(string nombreApellido)
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
            ds = db.ExecuteDataSet("Persona_Grid_Sel_sp", nombreApellido);
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="Persona"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="persona">El objeto <see cref="Persona"/> a insertar.</param>
		public void Insert(Persona persona)
		{
			if(persona == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
            try
            {
                DataSet _ds = db.ExecuteDataSet("Persona_Ins_sp", persona.CUIL, persona.PrimerNombre, persona.SegundoNombre, persona.Apellidos, persona.idTipoDocumento, persona.Documento, persona.Procedencia, persona.Email, persona.SincronismoOk, persona.UsuarioNT, persona.Academico, persona.FechaNacimiento, persona.Sexo, persona.IdPais,persona.Id_Dear);
                foreach (DataRow _rows in _ds.Tables[0].Rows)
                {
                    persona.Id = int.Parse(_rows[0].ToString());
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == SQL_ERROR_UK)
                    throw new Exception("No se puede guardar la persona. Ya existe otra persona con el mismo Nombre, Segundo Nombre, Apellido, Tipo de Documento y Número de Documento");
                else
                    throw ex;
            }
        }
		
		/// <summary>
		/// Actualiza un objeto <see cref="Persona"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="persona">El objeto <see cref="Persona"/> a actualizar.</param>
		public int Update(Persona persona)
		{
			if(persona == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
            return (db.ExecuteNonQuery("Persona_Upd_sp", persona.Id, persona.CUIL, persona.PrimerNombre, persona.SegundoNombre, persona.Apellidos, persona.idTipoDocumento, persona.Documento, persona.Procedencia, persona.Email, persona.SincronismoOk, persona.UsuarioNT, persona.Academico, persona.FechaNacimiento,persona.Sexo,persona.IdPais,persona.Id_Dear));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Persona"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="Persona" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("Persona_Del_sp", id));
		}
	}
}
