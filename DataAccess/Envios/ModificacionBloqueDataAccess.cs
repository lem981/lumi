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
    public class ModificacionBloqueDataAccess
    {
        private EntityAdapter<ModificacionBloque> _adapter = new EntityAdapter<ModificacionBloque>();
        private static PropertyMappingCollection _mappings = InitMappings();

        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("IdCambio", "IdCambio");
            mappings.Add("TipoCambio", "TipoCambio");
            mappings.Add("IdBloque", "IdBloque");
            mappings.Add("IdSiplac", "IdSiplac");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("Fecha", "Fecha");
            return mappings;
        }

        public List<ModificacionBloque> GetList(ModificacionBloque.TipoCambioEnum tipoCambio)
        {
            List<ModificacionBloque> modificacionesBloque;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_ModificacionBloque_Get_sp", Convert.ToInt32(tipoCambio), DBNull.Value, DBNull.Value, DBNull.Value))
            {
                modificacionesBloque = (List<ModificacionBloque>)this._adapter.Execute(reader, _mappings);
            }

            modificacionesBloque.ForEach(mb => mb.SetUnModified());
            return modificacionesBloque;
        }

        public List<ModificacionBloque> GetList(Bloque bloque)
        {
            List<ModificacionBloque> modificacionesBloque;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_ModificacionBloque_Get_sp", DBNull.Value, bloque.IdBloque,bloque.IdSiplac, bloque.IdEnvio))
            {
                modificacionesBloque = (List<ModificacionBloque>)this._adapter.Execute(reader, _mappings);
            }

            modificacionesBloque.ForEach(mb => mb.SetUnModified());
            return modificacionesBloque;
        }

        public List<ModificacionBloque> GetList(ModificacionBloque.TipoCambioEnum tipoCambio,Bloque bloque)
        {
            List<ModificacionBloque> modificacionesBloque;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_ModificacionBloque_Get_sp", Convert.ToInt32(tipoCambio), bloque.IdBloque, bloque.IdSiplac, bloque.IdEnvio))
            {
                modificacionesBloque = (List<ModificacionBloque>)this._adapter.Execute(reader, _mappings);
            }

            modificacionesBloque.ForEach(mb => mb.SetUnModified());
            return modificacionesBloque;
        }

        public int Insert(ModificacionBloque modificacionBloque)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_ModificacionBloque_Ins_sp",modificacionBloque.TipoCambio, modificacionBloque.IdBloque, modificacionBloque.IdSiplac, modificacionBloque.IdEnvio);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(ModificacionBloque modificacionBloque)
        {
            throw new NotImplementedException();
        }

        public List<ModificacionBloque> GetList(BloqueFrontEnd bloque)
        {
            List<ModificacionBloque> modificacionesBloque;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("Envio_ModificacionBloque_Get_sp", DBNull.Value, bloque.IdBloque, DBNull.Value, bloque.IdEnvio))
            {
                modificacionesBloque = (List<ModificacionBloque>)this._adapter.Execute(reader, _mappings);
            }

            modificacionesBloque.ForEach(mb => mb.SetUnModified());
            return modificacionesBloque;
        }
    }
}
