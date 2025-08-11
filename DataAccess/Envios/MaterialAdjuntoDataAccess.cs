using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Lumini.BusinessEntities.Envios;
using System.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using System.Data.SqlClient;

namespace Lumini.DataAccess.Envios
{
    public class MaterialAdjuntoDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<Material> _adapter = new EntityAdapter<Material>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdMaterial", "IdMaterial");
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("IdActividad", "IdActividad");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("NombreAdjunto", "NombreAdjunto");
            mappings.Add("ReferenciaAlDocumento", "ReferenciaAlDocumento");
            mappings.Add("enviado", "enviado");
            mappings.Add("LinkSingleClick", "LinkSingleClick");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("AdjuntoOriginal", "AdjuntoOriginal");
            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="MaterialAdjunto"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="MaterialAdjunto" /></param>
        /// <returns>Un objeto <see cref="MaterialAdjunto"/>.</returns>
        public Material Get(Material materialAdjunto)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Material_Adjunto_Get_sp", materialAdjunto.IdMaterial, materialAdjunto.IdActividad, materialAdjunto.IdBloque, materialAdjunto.IdEnvio))
            {
                materialAdjunto = this._adapter.ExecuteOne(reader, _mappings);
            }

            materialAdjunto.SetUnModified();

            return materialAdjunto;
        }

        public List<Material> GetList(Actividad actividad)
        {
            List<Material> materialesAdjunto;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Material_Adjunto_Get_sp", DBNull.Value, actividad.IdActividad, actividad.IdBloque, actividad.IdEnvio))
            {
                materialesAdjunto = (List<Material>)this._adapter.Execute(reader, _mappings);
            }

            materialesAdjunto.ForEach(m => m.SetUnModified());
            return materialesAdjunto;
        }

        public void Update(Material materialAdjunto)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Material_Adjunto_Upd_sp", materialAdjunto.IdMaterial, materialAdjunto.IdActividad, materialAdjunto.IdBloque, materialAdjunto.IdEnvio, materialAdjunto.NombreAdjunto, materialAdjunto.ReferenciaAlDocumento, materialAdjunto.Enviado, materialAdjunto.LinkSingleClick ,materialAdjunto.IdSiplac, materialAdjunto.AdjuntoOriginal );
        }

        public int Insert(Material materialAdjunto)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Material_Adjunto_Ins_sp", materialAdjunto.IdMaterial, materialAdjunto.IdActividad, materialAdjunto.IdBloque, materialAdjunto.IdEnvio, materialAdjunto.NombreAdjunto, materialAdjunto.ReferenciaAlDocumento, materialAdjunto.Enviado, materialAdjunto.LinkSingleClick, materialAdjunto.IdSiplac, materialAdjunto.AdjuntoOriginal);
            return Convert.ToInt32(ultimoIdentity);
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
                return (db.ExecuteNonQuery("Envio_Material_Adjunto_Del_sp", id));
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
