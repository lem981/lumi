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
    public class GestionDeCambioDataAccess
    {

        private EntityAdapter<GestionDeCambio> _adapter = new EntityAdapter<GestionDeCambio>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdGestionDeCambio", "IdGestionDeCambio");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("Procesada", "Procesada");
            mappings.Add("Fecha", "Fecha");
            mappings.Add("IdBloqueSiplac", "IdBloqueSiplac");
            mappings.Add("TipoGC", "TipoGC");
            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="GestionDeCambio"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="GestionDeCambio" /></param>
        /// <returns>Un objeto <see cref="GestionDeCambio"/>.</returns>
        public GestionDeCambio Get(GestionDeCambio gestionDeCambio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_GestionDeCambio_Get_sp", gestionDeCambio.IdGestionDeCambio, gestionDeCambio.IdEnvio))
            {
                gestionDeCambio = this._adapter.ExecuteOne(reader, _mappings);
            }

            return gestionDeCambio;
        }


        public List<GestionDeCambio> GetList(int idEnvio)
        {
            List<GestionDeCambio> gestionDeCambioes;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_GestionDeCambio_Get_sp", DBNull.Value, idEnvio))
            {
                gestionDeCambioes = (List<GestionDeCambio>)this._adapter.Execute(reader, _mappings);
            }
            return gestionDeCambioes;
        }

        public int Insert(GestionDeCambio gestionDeCambio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_GestionDeCambio_Ins_sp", gestionDeCambio.IdEnvio, gestionDeCambio.IdSiplac, gestionDeCambio.Procesada, gestionDeCambio.IdBloqueSiplac, gestionDeCambio.Fecha, Convert.ToInt32( gestionDeCambio.TipoGC) );
            return Convert.ToInt32(ultimoIdentity);
        }

        /// <summary>
        /// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Pais" /></param>
        public int Delete(int id,int idEnvio)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_GestionDeCambio_Del_sp", id,idEnvio));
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
