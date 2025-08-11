using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    public class DecidirResultadoDataAccess
    {
        private EntityAdapter<DecidirResultado> _adapter = new EntityAdapter<DecidirResultado>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("Moneda", "Moneda");
            mappings.Add("ValidacionDomicilio", "ValidacionDomicilio");
            mappings.Add("FechaHora", "FechaHora");
            mappings.Add("CodAutorizacion", "CodAutorizacion");
            mappings.Add("Cuotas", "Cuotas");
            mappings.Add("ValidaFechaNac", "ValidaFechaNac");
            mappings.Add("ValidaNroDoc", "ValidaNroDoc");
            mappings.Add("Titular","Titular");
            mappings.Add("Monto", "Monto");
            mappings.Add("MailComprador", "EmailComprador");
            mappings.Add("ValidaNroPuerta", "ValidaNroPuerta");
            mappings.Add("ValidaTipoDoc", "ValidaTipoDoc");
            mappings.Add("NroOperacion", "NroOperacion");
            mappings.Add("Resultado", "Resultado");
            mappings.Add("Tarjeta", "Tarjeta");
            return mappings;
        }

        /// <summary>
        /// Rertona el objeto DecidirResultado correspondiente al id
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        public DecidirResultado Get(int id)
        {
            DecidirResultado entity;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("DecidirResultado_Get_Sp", id))
            {
                entity = this._adapter.ExecuteOne(reader, _mappings);
            }
            return entity;
        }

        /// <summary>
        /// Retorna el objeto DecidirResultado correspondiente al número de operación
        /// </summary>
        /// <param name="nroOperacion"></param>
        /// <returns></returns>
        public DecidirResultado GetNroOperacion(int nroOperacion)
        {
            DecidirResultado entity;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("DecidirResultado_GetNroOperacion_Sp", nroOperacion))
            {
                entity = this._adapter.ExecuteOne(reader, _mappings);
            }
            return entity;
        }

        /// <summary>
        /// Retorna la lista DecidirResultado
        /// </summary>
        /// <returns></returns>
        public List<DecidirResultado> GetList()
        {
            List<DecidirResultado> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("DecidirResultado_Sel_Sp"))
            {
                objects = (List<DecidirResultado>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Persite los datos
        /// </summary>
        /// <param name="dObject"></param>
        public void Insert(DecidirResultado dObject)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("DecidirResultado_Ins_SP", dObject.Monto, dObject.ValidacionDomicilio, dObject.FechaHora, dObject.CodAutorizacion,
                dObject.Cuotas, dObject.ValidaFechaNac, dObject.ValidaNroDoc, dObject.Titular, dObject.Monto, dObject.MailComprador, dObject.ValidaNroPuerta,
                dObject.ValidaTipoDoc, dObject.NroOperacion, dObject.Resultado, dObject.Tarjeta);
        }

    }
}
