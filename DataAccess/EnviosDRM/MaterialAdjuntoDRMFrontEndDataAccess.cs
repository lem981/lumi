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
    public class MaterialAdjuntoDRMFrontEndDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<MaterialDRMFrontEnd> _adapter = new EntityAdapter<MaterialDRMFrontEnd>();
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
        /// Retorna un objeto List generico, con todos los/as AuditoriaNegocio.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialDRMFrontEnd> GetList(int EnvioId)
        {
            List<MaterialDRMFrontEnd> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_DRM_Material_Adjunto_Envio_Get_sp", EnvioId))
            {
                objects = (List<MaterialDRMFrontEnd>)this._adapter.Execute(reader, _mappings);
            }

            return objects;
        }


    }
}
