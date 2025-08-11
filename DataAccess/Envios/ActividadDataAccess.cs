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
    public class ActividadDataAccess
    {
        private EntityAdapter<Actividad> _adapter = new EntityAdapter<Actividad>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdActividad", "IdActividad");
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("Horario", "Horario");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("EsNueva", "EsNueva");
            mappings.Add("FechaAlta", "FechaAlta");
            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Actividad"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Actividad" /></param>
        /// <returns>Un objeto <see cref="Actividad"/>.</returns>
        public Actividad Get(Actividad actividad)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Actividad_Get_sp", actividad.IdActividad, actividad.IdBloque, actividad.IdEnvio))
            {
                actividad = this._adapter.ExecuteOne(reader, _mappings);
            }

            actividad.SetUnModified();

            return actividad;
        }


        public List<Actividad> GetList(Bloque bloque)
        {
            List<Actividad> actividades;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_Actividad_Get_sp", DBNull.Value, bloque.IdBloque, bloque.IdEnvio))
            {
                actividades = (List<Actividad>)this._adapter.Execute(reader, _mappings);
            }

            actividades.ForEach(a => a.SetUnModified());
            return actividades;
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
                return (db.ExecuteNonQuery("Envio_Actividad_Del_sp", id));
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

        public void Update(Actividad actividad)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Actividad_Upd_sp", actividad.IdActividad, actividad.IdBloque, actividad.IdEnvio, actividad.IdSiplac, actividad.Horario, actividad.Titulo);
        }

        public int Insert(Actividad actividad)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Actividad_Ins_sp", actividad.IdActividad, actividad.IdBloque, actividad.IdEnvio, actividad.IdSiplac, actividad.Horario, actividad.Titulo,DateTime.Now);
            return Convert.ToInt32(ultimoIdentity);
        }

    }
}
