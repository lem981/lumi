using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Lumini.BusinessEntities.Envios;
using QServices.ComponentLibrary.Collections.Adapters;
using System.Data;

namespace Lumini.DataAccess.Envios
{
    public class MaterialCambioDataAccess
    {
        private EntityAdapter<MaterialCambio> _adapter = new EntityAdapter<MaterialCambio>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdMaterialCambio", "IdMaterialCambio");
            mappings.Add("IdGestionDeCambio", "IdGestionDeCambio");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("IdMaterial", "IdMaterial");
            mappings.Add("IdActividad", "IdActividad");
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("AdjuntoOriginal", "AdjuntoOriginal");
            mappings.Add("LinkSingleClick", "LinkSingleClick");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("Agregado", "Agregado");
            mappings.Add("Eliminado", "Eliminado");
            mappings.Add("FechaCreacion", "FechaCreacion");
            mappings.Add("AtributoModificado", "AtributoModificado");
            mappings.Add("EnCarpeta", "EnCarpeta");

            return mappings;
        }
        public void Insert(Material material)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_MaterialCambio_Ins_sp", material.IdGestionDeCambio, material.IdSiplac, material.IdMaterial, material.IdActividad, material.IdBloque, material.IdEnvio, material.AdjuntoOriginal, (object)material.LinkSingleClick ?? DBNull.Value, (object)material.Titulo ?? DBNull.Value, material.EnAgregacion, material.EnEliminacion,material.EnModificacionAtributo, DateTime.Now,material.EnCarpeta);
        }


        public List<MaterialCambio> GetList(int idGestionDeCambio)
        {
            List<MaterialCambio> materialesCambio;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_MaterialCambio_GetFromGestionDeCambio_sp", idGestionDeCambio))
            {
               materialesCambio  = (List<MaterialCambio>)this._adapter.Execute(reader, _mappings);
            }

            return materialesCambio;
        }
    }
}
