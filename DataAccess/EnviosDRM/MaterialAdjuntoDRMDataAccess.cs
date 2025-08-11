using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities.EnviosDRM;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using System.Data.SqlClient;

namespace Lumini.DataAccess.EnviosDRM
{
    public class MaterialAdjuntoDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<MaterialDRM> _adapter = new EntityAdapter<MaterialDRM>();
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
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("NombreAdjunto", "NombreAdjunto");
            mappings.Add("ReferenciaAlDocumento", "ReferenciaAlDocumento");
            mappings.Add("Enviado", "Enviado");
            mappings.Add("EnCarpeta", "EnCarpeta");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("Tipo", "TiPoMaterial");
            mappings.Add("Origen", "Origen");
            mappings.Add("AdjuntoOriginal", "AdjuntoOriginal");
            mappings.Add("LinkSingleClick", "LinkSingleClick");
            mappings.Add("Comentario", "Comentario");
            mappings.Add("Codigo", "Codigo");
            mappings.Add("Titulo", "NombreAdjunto");
            mappings.Add("Peso", "Peso");
            mappings.Add("TipoId", "TipoMaterialId");
            mappings.Add("Documento", "Documento");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="MaterialAdjunto"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="MaterialAdjunto" /></param>
        /// <returns>Un objeto <see cref="MaterialAdjunto"/>.</returns>
        public MaterialDRM Get(int MaterialId)
        {
            MaterialDRM materialAdjuntoDRM;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Material_Adjunto_Get_sp", MaterialId))
            {
                materialAdjuntoDRM = this._adapter.ExecuteOne(reader, _mappings);
            }

            if (materialAdjuntoDRM != null)
                materialAdjuntoDRM.SetUnModified();

            return materialAdjuntoDRM;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialDRM> GetList(int EnvioId)
        {
            List<MaterialDRM> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Material_Adjunto_Envio_Get_sp", EnvioId))
            {
                objects = (List<MaterialDRM>)this._adapter.Execute(reader, _mappings);
            }

            objects.ForEach(m => m.SetUnModified());

            return objects;
        }

   


        public int Insert(MaterialDRM material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_DRM_Material_Adjunto_Ins_sp", material.IdMaterial, material.IdEnvio, material.NombreAdjunto, material.ReferenciaAlDocumento, material.Enviado, material.EnCarpeta, material.IdSiplac, material.AdjuntoOriginal, (object)material.LinkSingleClick ?? DBNull.Value, (object)material.Comentario ?? DBNull.Value, material.Peso, material.Documento);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(MaterialDRM material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Material_Adjunto_Upd_sp", material.IdMaterial, material.IdEnvio, material.NombreAdjunto, material.ReferenciaAlDocumento, material.Enviado, material.EnCarpeta, material.IdSiplac, material.AdjuntoOriginal, (object)material.LinkSingleClick ?? DBNull.Value, (object)material.Comentario ?? DBNull.Value, material.Peso, material.Documento);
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
                return (db.ExecuteNonQuery("Envio_DRM_Material_Adjunto_Del_sp", id));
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
