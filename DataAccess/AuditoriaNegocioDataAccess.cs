using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
	/// <summary>
	/// Acceso a datos para la entidad AuditoriaNegocio
	/// </summary>
	public class AuditoriaNegocioDataAccess : DataAccessComponent
	{
		private EntityAdapter<AuditoriaNegocio> _adapter = new EntityAdapter<AuditoriaNegocio>();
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
			mappings.Add("IdObjeto","Id_Objeto");
			mappings.Add("IdDatoNegocio","Id_DatoNegocio");
			mappings.Add("Propiedad","Propiedad");
			mappings.Add("Estado","Estado");
			mappings.Add("Fecha","Fecha");
			mappings.Add("UsuarioNT","UsuarioNT");
			mappings.Add("UsuarioNombre","UsuarioNombre");
			mappings.Add("ValorAnterior","ValorAnterior");
			mappings.Add("ValorAnterior","ValorAnterior");
			mappings.Add("ValorNuevo","ValorNuevo");
			mappings.Add("ValorNuevo","ValorNuevo");
			
			return mappings;
		}
	
		/// <summary>
		/// Retorna un objeto <see cref="AuditoriaNegocio"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="AuditoriaNegocio" /></param>
		/// <returns>Un objeto <see cref="AuditoriaNegocio"/>.</returns>
		public AuditoriaNegocio Get (int id)
		{
			AuditoriaNegocio auditoriaNegocio;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("AuditoriaNegocio_Get_sp", id))
			{
				 auditoriaNegocio = this._adapter.ExecuteOne(reader, _mappings);
			}
			return auditoriaNegocio;
		}
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as AuditoriaNegocio.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<AuditoriaNegocio> List()
		{
			ICollection<AuditoriaNegocio> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("AuditoriaNegocio_Sel_sp"))
			{
				objects = this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<AuditoriaNegocio> GetList()
		{
			List<AuditoriaNegocio> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("AuditoriaNegocio_Sel_sp"))
			{
				objects = (List<AuditoriaNegocio>)this._adapter.Execute(reader, _mappings);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
		///  e inserta un item especifico
		/// </summary>
        	/// <param name="value">Valor del item a insertar</param>
        	/// <param name="text">Texto del item a insertar</param>
		/// <returns>Un objeto List generico.</returns>
		public List<AuditoriaNegocio> GetList(string value, string text)
		{
			List<AuditoriaNegocio> objects;
			Database db = DatabaseFactory.CreateDatabase();
			using(IDataReader reader = db.ExecuteReader("AuditoriaNegocio_Sel_sp"))
			{
				objects = (List<AuditoriaNegocio>)this._adapter.Execute(reader, _mappings);
                		this.AddItem(objects, typeof(AuditoriaNegocio), value, text);
			}
			return objects;
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as AuditoriaNegocio.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet()
		{
			DataSet ds = new DataSet(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			ds = db.ExecuteDataSet("AuditoriaNegocio_Sel_sp");
			return(ds);
		}
		
		/// <summary>
		/// Inserta un objeto <see cref="AuditoriaNegocio"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="auditoriaNegocio">El objeto <see cref="AuditoriaNegocio"/> a insertar.</param>
		public void Insert(AuditoriaNegocio auditoriaNegocio)
		{
			if(auditoriaNegocio == null)
				throw new ArgumentException(this.ToString());

			Database db = DatabaseFactory.CreateDatabase();
			db.ExecuteScalar("AuditoriaNegocio_Ins_sp", auditoriaNegocio.IdObjeto,auditoriaNegocio.IdDatoNegocio,auditoriaNegocio.Propiedad,auditoriaNegocio.Estado,auditoriaNegocio.Fecha,auditoriaNegocio.UsuarioNT,auditoriaNegocio.UsuarioNombre,auditoriaNegocio.ValorAnterior,auditoriaNegocio.ValorAnterior,auditoriaNegocio.ValorNuevo,auditoriaNegocio.ValorNuevo);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="AuditoriaNegocio"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="auditoriaNegocio">El objeto <see cref="AuditoriaNegocio"/> a actualizar.</param>
		public int Update(AuditoriaNegocio auditoriaNegocio)
		{
			if(auditoriaNegocio == null)
				throw new ArgumentException(this.ToString());
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("AuditoriaNegocio_Upd_sp", auditoriaNegocio.Id,auditoriaNegocio.IdObjeto,auditoriaNegocio.IdDatoNegocio,auditoriaNegocio.Propiedad,auditoriaNegocio.Estado,auditoriaNegocio.Fecha,auditoriaNegocio.UsuarioNT,auditoriaNegocio.UsuarioNombre,auditoriaNegocio.ValorAnterior,auditoriaNegocio.ValorAnterior,auditoriaNegocio.ValorNuevo,auditoriaNegocio.ValorNuevo));
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="AuditoriaNegocio"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El Id del objeto <see cref="AuditoriaNegocio" /></param>
		public int Delete (int id)
		{
			Database db = DatabaseFactory.CreateDatabase();
			return(db.ExecuteNonQuery("AuditoriaNegocio_Del_sp", id));
		}

        /// <summary>
        /// Retorno el dataset con los datos para la cabecera del auditoria
        /// </summary>
        /// <param name="entityName"></param>
        /// <param name="idMaterial"></param>
        /// <returns></returns>
        public DataSet GetAuditoriaCabecera(object entityName, object idMaterial, object fecha, object userName)
        {
            string _objetoId = System.Configuration.ConfigurationSettings.AppSettings[entityName.ToString().ToUpper()];

            if(fecha == null)
                fecha = DBNull.Value;

            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("AuditoriaCabecera_Sel_sp", int.Parse(_objetoId),idMaterial, fecha, userName);
        }

        public DataSet GetAuditoriaDatos(object idObjetoNegocio,object idDatoNegocio, object Fecha)
        {   
            Database db = DatabaseFactory.CreateDatabase();
            DataSet _ds = db.ExecuteDataSet("AuditoriaDatos_Sel_sp", idObjetoNegocio, idDatoNegocio, Fecha);
            return _ds;
        }


	}
}