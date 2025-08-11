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
    public class MaterialDRMDataAccess : Lumini.BusinessEntities.DataAccessComponent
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
            mappings.Add("Titulo", "Titulo");
            mappings.Add("Peso", "Peso");
            mappings.Add("TipoId", "TipoMaterialId");
            mappings.Add("Documento", "Documento");
            mappings.Add("Copias", "Copias");
            mappings.Add("IdPedidoDetalle", "IdPedidoDetalle");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Material"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Material" /></param>
        /// <returns>Un objeto <see cref="Material"/>.</returns>
        public MaterialDRM Get(MaterialDRM material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Material_Get_sp", material.IdMaterial, material.IdEnvio))
            {
                material = this._adapter.ExecuteOne(reader, _mappings);
            }

            material.SetUnModified();
            return material;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="idMaterial"></param>
        /// <returns></returns>
        public MaterialDRM GetByID(int idMaterial)
        {
            MaterialDRM material;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Material_GetByID_sp", idMaterial))
            {
                material = this._adapter.ExecuteOne(reader, _mappings);
            }

            material.SetUnModified();

            return material;
        }

        public string SetNombreAdjunto(MaterialDRM material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            string nombreAdjunto = null;
            using (IDataReader NombreAdjunto = db.ExecuteReader("Envio_Material_MaterialAcademico_Get_sp", material.IdSiplac))
            {
                if (NombreAdjunto.Read())
                    nombreAdjunto = NombreAdjunto["AdjuntoOriginal"].ToString();

            }
            return nombreAdjunto;
        }


        public List<MaterialDRM> GetList(int idenvio)
        {
            List<MaterialDRM> materiales = new List<MaterialDRM>();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Material_Get_sp", DBNull.Value, idenvio))
            {
                materiales = (List<MaterialDRM>)this._adapter.Execute(reader, _mappings);
            }

            materiales.ForEach(m => m.SetUnModified());

            return materiales;
        }

        public int Insert(MaterialDRM material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_DRM_Material_Ins_sp", material.IdMaterial, material.IdEnvio, material.NombreAdjunto, material.ReferenciaAlDocumento, material.Enviado, material.EnCarpeta, material.IdSiplac, material.AdjuntoOriginal, (object)material.LinkSingleClick ?? DBNull.Value, (object)material.Comentario ?? DBNull.Value, material.Peso, material.Documento, material.Copias, material.IdPedidoDetalle);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(MaterialDRM material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_DRM_Material_Upd_sp", material.IdMaterial, material.IdEnvio, material.NombreAdjunto, material.ReferenciaAlDocumento, material.Enviado, material.EnCarpeta, material.IdSiplac, material.AdjuntoOriginal, (object)material.LinkSingleClick ?? DBNull.Value, (object)material.Comentario ?? DBNull.Value, material.Peso, material.Documento, material.Copias, material.IdPedidoDetalle);
        }

        /// <summary>
        /// Elimina un objeto <see cref="Pais"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="Pais" /></param>
        public int Delete(MaterialDRM material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            try
            {
                return (db.ExecuteNonQuery("Envio_DRM_Material_Del_sp", material.IdMaterial));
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

        public byte[] GetAttachment(int materialID)
        {
            byte[] file = null;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Material_GetAdjunto_sp", materialID))
            {
                if(reader.Read()){
                    file = (byte[])reader["DocumentoPDF"];
                }
                 
            }


            return file;
            
        }

        public string GetOrigen(int materialID)
        {
            Database db = DatabaseFactory.CreateDatabase();
            string origen = String.Empty;
            using (IDataReader reader = db.ExecuteReader("Envio_Material_GetOrigen_sp", materialID))
            {
                if (reader.Read())
                {
                    origen = (string)reader["Origen"];
                }

            }


            return origen;
        }

        /// <summary>
        /// Obtiene el Tipo de Material para el Material indicado.
        /// </summary>
        /// <param name="materialId">Id del material a obtener el tipo de material.</param>
        /// <returns></returns>
        public int GetTipoMaterialId(int materialId)
        {
            var db = DatabaseFactory.CreateDatabase();
            var tipoMaterialId = 0;
            using (var reader = db.ExecuteReader("Envio_Material_GetTipo_sp", materialId))
            {
                if (reader.Read())
                    tipoMaterialId = (int)reader["TipoMaterialId"];
            }

            return tipoMaterialId;
        }
    }
}
