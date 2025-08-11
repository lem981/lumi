using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;

namespace Lumini.DataAccess.Envios
{
    public class ProfesorDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Profesor> _adapter = new EntityAdapter<Profesor>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("IdActividad", "IdActividad");
            mappings.Add("IdProfesor", "IdProfesor");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("Nombre", "Nombre");
            mappings.Add("Apellido", "Apellido");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("EsNuevo", "EsNuevo");
            mappings.Add("Documento", "Documento");
            mappings.Add("TipoDocumento", "TipoDocumento");
            mappings.Add("ADNickName", "ADNickName");
            mappings.Add("FechaAlta", "FechaAlta");
            mappings.Add("Dedicacion", "Dedicacion");
            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Profesor"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Profesor" /></param>
        /// <returns>Un objeto <see cref="Profesor"/>.</returns>
        public Profesor Get(Profesor profesor)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Profesor_Get_sp", profesor.IdEnvio, profesor.IdActividad, profesor.IdBloque, profesor.IdProfesor))
            {
                profesor = this._adapter.ExecuteOne(reader, _mappings);
            }

            profesor.SetUnModified();

            return profesor;
        }

        public List<Profesor> GetList(Actividad actividad)
        {
            List<Profesor> profesores = new List<Profesor>();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Profesor_Get_sp", actividad.IdEnvio, actividad.IdActividad,  actividad.IdBloque, DBNull.Value))
            {
                profesores = (List<Profesor>)this._adapter.Execute(reader, _mappings);
            }

            profesores.ForEach(m => m.SetUnModified());

            return profesores;
        }

        public List<Profesor> GetList(int IdBloque,int IdEnvio)
        {
            List<Profesor> profesores = new List<Profesor>(); 
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Profesor_Get_sp", IdEnvio, DBNull.Value, IdBloque, DBNull.Value))
            {
                profesores = (List<Profesor>)this._adapter.Execute(reader, _mappings);
            }

            profesores.ForEach(m => m.SetUnModified());

            return profesores;
        }

        public int Insert(Profesor profesor)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Profesor_Ins_sp", profesor.IdEnvio, profesor.IdActividad, profesor.IdBloque, profesor.IdSiplac, (object)profesor.Apellido ?? DBNull.Value, (object)profesor.Nombre ?? DBNull.Value, (object)profesor.Titulo ?? DBNull.Value, DateTime.Now, (object)profesor.Documento ?? DBNull.Value, (object)profesor.TipoDocumento ?? DBNull.Value, (object)profesor.ADNickName ?? DBNull.Value, profesor.Dedicacion);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(Profesor profesor)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Profesor_Upd_sp", profesor.IdProfesor, profesor.IdEnvio, profesor.IdActividad, profesor.IdBloque, profesor.IdSiplac, (object)profesor.Apellido ?? DBNull.Value, (object)profesor.Nombre ?? DBNull.Value, (object)profesor.Titulo ?? DBNull.Value, DateTime.Now, (object)profesor.Documento ?? DBNull.Value, (object)profesor.TipoDocumento ?? DBNull.Value, (object)profesor.ADNickName ?? DBNull.Value, profesor.Dedicacion);
        }

        /// <summary>
        /// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Pais" /></param>
        public int Delete(int id)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_Profesor_Del_sp", id));
            }
            catch (SqlException ex)
            {
                if (ex.Number == Constantes.SQL_ERROR_FK)
                    throw new Exception(Lumini.BusinessEntities.WebConfigEntity.GetValueByKay(Lumini.BusinessEntities.KEYs.MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES));
                else
                    throw new Exception(ex.Message);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void EliminarPorfesores(int idEnvio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                db.ExecuteNonQuery("Envio_Profesor_DelPorEnvio_sp", idEnvio);
            }
            catch (SqlException ex)
            {
                if (ex.Number == Constantes.SQL_ERROR_FK)
                    throw new Exception(Lumini.BusinessEntities.WebConfigEntity.GetValueByKay(Lumini.BusinessEntities.KEYs.MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES));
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
