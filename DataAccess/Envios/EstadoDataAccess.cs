using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using Lumini.BusinessEntities.Envios;
using System.Data.SqlClient;

namespace Lumini.DataAccess.Envios
{
    public class EstadoDataAccess :Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Estado> _adapter = new EntityAdapter<Estado>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdEstado", "IdEstado");
            mappings.Add("Nombre", "Nombre");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Estado"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Estado" /></param>
        /// <returns>Un objeto <see cref="Estado"/>.</returns>
        public Estado Get(int Id)
        {
            Estado estado;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Estado_Get_sp", Id))
            {
                estado = this._adapter.ExecuteOne(reader, _mappings);
            }

            estado.SetUnModified();

            return estado;
        }

        public List<Estado> GetEstados(int IdLineaPrograma, int idPrograma, int IdEdicion, int IdModulo, int IdMateria, DateTime? FechaDesde)
        {
            List<Estado> estados;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Estado_Get_Estados_sp", IdLineaPrograma != 0 ? (Object)IdLineaPrograma : DBNull.Value, idPrograma != 0 ? (Object)idPrograma : DBNull.Value, IdEdicion != 0 ? (Object)IdEdicion.ToString() : DBNull.Value, IdModulo != 0 ? (Object)IdModulo : DBNull.Value, IdMateria != 0 ? (Object)IdMateria : DBNull.Value, (object) FechaDesde ?? DBNull.Value))
            {
                estados = (List<Estado>)this._adapter.Execute(reader, _mappings);
            }
            return estados;
        }

        /// <summary>
        /// Inserta un objeto <see cref="Estado"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="estado">El objeto <see cref="Estado"/> a insertar.</param>
        public int Insert(Estado estado)
        {
            if (estado == null)
                throw new ArgumentException(this.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Estado_Ins_sp", estado.IdEstado, estado.Nombre);
            return Convert.ToInt32(ultimoIdentity);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Estado"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="estado">El objeto <see cref="Estado"/> a actualizar.</param>
        public int Update(Estado estado)
        {
            if (estado == null)
                throw new ArgumentException(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            return (db.ExecuteNonQuery("Envio_Estado_Upd_sp", estado.IdEstado, estado.Nombre));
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
                return (db.ExecuteNonQuery("Envio_Estado_Del_sp", id));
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
