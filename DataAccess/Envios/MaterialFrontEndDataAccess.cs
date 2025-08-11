using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;
using QServices.ComponentLibrary.Collections.Adapters;

namespace Lumini.DataAccess.Envios
{
    public class MaterialFrontEndDataAccess
    {
        private EntityAdapter<MaterialFrontEnd> _adapter = new EntityAdapter<MaterialFrontEnd>();
        private static PropertyMappingCollection _mappings = InitMappings();

        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdMaterial", "IdMaterial");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("Codigo", "Codigo");
            mappings.Add("Peso", "Peso");
            mappings.Add("Tipo", "Tipo");
            mappings.Add("AdjuntoOriginal", "AdjuntoOriginal");
            mappings.Add("Eliminado", "Eliminado");
            mappings.Add("Agregado", "Agregado");
            mappings.Add("LinkSingleClick", "LinkSingleClick");
            mappings.Add("GestionDeCambioPendiente", "GestionDeCambioPendiente");
            mappings.Add("EnCarpeta", "EnCarpeta");
            mappings.Add("Comentario", "Comentario");

            return mappings;
        }

        public List<MaterialFrontEnd> GetList(ActividadFrontEnd actividad,string culture)
        {
            List<MaterialFrontEnd> materiales = new List<MaterialFrontEnd>();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_MaterialFrontEnd_Get_sp", actividad.IdActividad, actividad.IdBloque,culture.StartsWith("es") ?"es":"en"))
            {
                materiales = (List<MaterialFrontEnd>)this._adapter.Execute(reader, _mappings);
            }

            return materiales;
        }

    }
}
