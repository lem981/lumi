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
    public class BloqueDataAccess
    {
        private EntityAdapter<Bloque> _adapter = new EntityAdapter<Bloque>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("Terminado", "Terminado");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("Materia", "Materia");
            mappings.Add("Area", "Area");
            mappings.Add("Turno", "Turno");
            mappings.Add("Fecha", "Fecha");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("Aula", "Aula");
            mappings.Add("Horario", "Horario");
            mappings.Add("Peso", "Peso");
            mappings.Add("Equipo", "Equipo");
            mappings.Add("TipoBloque", "TipoBloque");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Bloque"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Bloque" /></param>
        /// <returns>Un objeto <see cref="Bloque"/>.</returns>
        public Bloque Get(int IdEnvio, int idBloque)
        {
            Bloque bloque;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Bloque_Get_sp", idBloque, IdEnvio))
            {
                bloque = this._adapter.ExecuteOne(reader, _mappings);
            }

            bloque.SetUnModified();

            return bloque;
        }


        public List<Bloque> GetList(int IdEnvio)
        {
            List<Bloque> bloques;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Bloque_Get_sp", DBNull.Value, IdEnvio))
            {
                bloques = (List<Bloque>)this._adapter.Execute(reader, _mappings);
            }

            bloques.ForEach(a => a.SetUnModified());

            return bloques;
        }

        public int Insert(Bloque bloque)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Bloque_Ins_sp", bloque.IdBloque, bloque.IdEnvio, bloque.Terminado, bloque.Titulo, bloque.Materia, bloque.Area, bloque.Turno, bloque.Fecha, bloque.IdSiplac, bloque.Aula, bloque.Horario, bloque.Peso, bloque.Equipo, bloque.TipoBloque);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(Bloque bloque)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Bloque_Upd_sp", bloque.IdBloque, bloque.IdEnvio, bloque.Terminado, bloque.Titulo, bloque.Materia, bloque.Area, bloque.Turno, bloque.Fecha, bloque.IdSiplac, bloque.Aula, bloque.Horario, bloque.Peso, bloque.Equipo, bloque.TipoBloque);
        }

        /// <summary>
        ///  Elimina un bloque
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public int Delete(int idBloque)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_Bloque_Del_sp", idBloque));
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
