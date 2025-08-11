using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using System.Data;
using Lumini.DataAccess.Envios;
using System.IO;
using System.Configuration;


namespace Lumini.BusinessLogic.Envios
{
    public class MaterialManager
    {

        private MaterialDataAccess _materialDataAccess = new MaterialDataAccess();
        private string documentoFile = @"C:\Documentos de materiales\";

        /// <summary>
        /// Retorna un objeto <see cref="Material"/>, segun su primary key.
        /// </summary>
        /// <param name="material">El atributo Material del objeto <see cref="Material" /></param>
        /// <returns>Un objeto <see cref="Material"/>.</returns>
        public Material Get(Material material)
        {
            return this._materialDataAccess.Get(material);
        }

        public Material GetByID(int idMaterial)
        {
            return this._materialDataAccess.GetByID(idMaterial);
        }

        public string SetAdjuntoOriginal(Material material)
        {
            return this._materialDataAccess.SetNombreAdjunto(material);
        }

        public List<Material> GetList(Actividad actividad)
        {
            return this._materialDataAccess.GetList(actividad);
        }

        public void InsertOrUpdate(Material material)
        {
            if (material.IdMaterial != -1)
            {
                if (material.Modified)
                {
                    this._materialDataAccess.Update(material);
                }
            }
            else
            {
                int id = this._materialDataAccess.Insert(material);
                new ReflectionManager().setId(material, "IdMaterial", id);

            }
            material.SetUnModified();
        }

        /// <summary>
        /// Elimina un objeto <see cref="MaterialPedido"/> de la base de datos segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialPedido" /></param>
        public void Delete(Material material)
        {
            int rowsAffected = this._materialDataAccess.Delete(material);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        public void GuardarDocumento(string nombreDocumento, byte[] documento)
        {
            if (documento.Length == 0) 
                return;

            using (FileStream fileStream = File.Create(documentoFile + nombreDocumento, (int)documento.Length))
            {
                fileStream.Write(documento, 0, documento.Length);
            }
        }

        public void EliminarDocumento(string nombreDocumento)
        {
            File.Delete(documentoFile + nombreDocumento);
        }

        public byte[] AbrirDocumento(string nombreDocumento)
        {
            FileStream fileStream = new FileStream(documentoFile + nombreDocumento, FileMode.Open, FileAccess.Read);
            byte[] documento = new byte[fileStream.Length];
            int bytesRead = fileStream.Read(documento, 0, documento.Length);
            return documento;
            //return File(documento, "application/pdf");
        }



        public byte[] GetAttachment(int materialID)
        {
            return _materialDataAccess.GetAttachment(materialID);
        }

        public string GetOrigen(string materialID)
        {
            return _materialDataAccess.GetOrigen(Convert.ToInt32(materialID));
        }

        public int GetTipoId(string materialId)
        {
            return _materialDataAccess.GetTipoMaterialId(Convert.ToInt32(materialId));
        }
    }
}
