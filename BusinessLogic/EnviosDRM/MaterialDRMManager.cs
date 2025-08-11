using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.EnviosDRM;
using System.Data;
using Lumini.DataAccess.EnviosDRM;
using System.IO;
using System.Configuration;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities;


namespace Lumini.BusinessLogic.EnviosDRM
{
    public class MaterialDRMManager
    {

        private MaterialDRMDataAccess _materialDRMDataAccess = new MaterialDRMDataAccess();
        private string documentoFile = @"C:\Documentos de materiales DRM\";

        /// <summary>
        /// Retorna un objeto <see cref="Material"/>, segun su primary key.
        /// </summary>
        /// <param name="material">El atributo Material del objeto <see cref="Material" /></param>
        /// <returns>Un objeto <see cref="Material"/>.</returns>
        public MaterialDRM Get(MaterialDRM material)
        {
            return this._materialDRMDataAccess.Get(material);
        }

        public MaterialDRM GetByID(int idMaterial)
        {
            return this._materialDRMDataAccess.GetByID(idMaterial);
        }

        public string SetAdjuntoOriginal(MaterialDRM material)
        {
            return this._materialDRMDataAccess.SetNombreAdjunto(material);
        }

        public List<MaterialDRM> GetList(EnvioDRM envio)
        {
            return this._materialDRMDataAccess.GetList(envio.IdEnvio);
        }

        public void InsertOrUpdate(MaterialDRM material)
        {
            if (material.IdMaterial != -1)
            {
                if (material.Modified)
                {
                    material.Peso = ((byte[])(new MaterialAcademicoManager()).Get(material.IdSiplac).DocumentoPDF).Length;
                    this._materialDRMDataAccess.Update(material);
                }
            }
            else
            {
                material.Peso = ((byte[])(new MaterialAcademicoManager()).Get(material.IdSiplac).DocumentoPDF).Length;
                int id = this._materialDRMDataAccess.Insert(material);
                new ReflectionManager().setId(material, "IdMaterial", id);

            }
            material.SetUnModified();
        }

        /// <summary>
        /// Elimina un objeto <see cref="MaterialPedido"/> de la base de datos segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialPedido" /></param>
        public void Delete(MaterialDRM material)
        {
            int rowsAffected = this._materialDRMDataAccess.Delete(material);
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
            return _materialDRMDataAccess.GetAttachment(materialID);
        }

        public string GetOrigen(string materialID)
        {
            return _materialDRMDataAccess.GetOrigen(Convert.ToInt32(materialID));
        }

        public int GetTipoId(string materialId)
        {
            return _materialDRMDataAccess.GetTipoMaterialId(Convert.ToInt32(materialId));
        }

        public MaterialDRM MapperMaterialAcademico(MaterialAcademico materialacademico)
        {
            MaterialDRM material = new MaterialDRM();

            material.IdSiplac           = Convert.ToInt32(materialacademico.Id);
            material.AdjuntoOriginal    = new MaterialDRMManager().SetAdjuntoOriginal(material);
            material.Codigo             = materialacademico.Codigo;
            material.Origen             = new MaterialDRMManager().GetOrigen(materialacademico.Id.ToString());
            material.TipoId             = materialacademico.IdTipoMaterial;
            material.Tipo               = materialacademico.TipoMaterial;
            material.Titulo             = materialacademico.Titulo;
            material.CodigoSiplac       = materialacademico.Codigo;
            material.Comentario         = materialacademico.Observaciones;
            material.Documento          = materialacademico.DocumentoPDF;

            if (material.Origen.ToString() == "IESE" && (material.Tipo.ToString() == "Nota Técnica" || material.Tipo.ToString() == "Caso"))
            {
                byte[] file     = null;
                var pathIESE    = ConfigurationSettings.AppSettings["MATERIAL_ORIGEN_ENVIO_IESE_APERTURA"] + Convert.ToInt32(materialacademico.Id).ToString() + ".pdf";
                file            = File.ReadAllBytes(pathIESE);

                material.Documento = file;
            }

            return material;
        }


        /// <summary>
        /// Dada una lista de materiales, filtra los que estan marcados como "EnEliminacion", eliminandolos.
        /// </summary>
        /// <param name="destinatarios">Lista de materiales a filtrar.</param>
        /// <returns>Lista de materiales filtrada.</returns>
        public List<MaterialDRM> FiltrarMaterialesEliminados(IList<MaterialDRM> materiales)
        {
            var matFiltrados = new List<MaterialDRM>();
            foreach (var mat in materiales)
            {
                if (mat.EnEliminacion && mat.IdMaterial != -1)
                    Delete(mat);
                
                if (!mat.EnEliminacion)
                    matFiltrados.Add(mat);
            }

            return matFiltrados;
        }

    }
}
