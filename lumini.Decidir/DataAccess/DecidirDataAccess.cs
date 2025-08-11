using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace Lumini.Decidir.DataAccess
{
    public class DecidirDataAccess
    {
        public static void DecidirResultadoInsert(string moneda, string validarcionDomicilio, DateTime fechaHora, string codAutorizacion,
            int cuotas, string validarFechaNac, string validarNroDoc, string titular, decimal monto, string emailComprador,string validarNroPuerta, 
            string validarTipoDoc, int nroOperacion, string resultado, string tarjeta)
        {
            Database db = DatabaseFactory.CreateDatabase();

            db.ExecuteNonQuery("DecidirResultado_Ins_SP", moneda, validarcionDomicilio, fechaHora, codAutorizacion, cuotas, validarFechaNac, validarNroDoc,
                titular, monto, emailComprador, validarNroPuerta, validarTipoDoc, nroOperacion, resultado, tarjeta);
        }
    }
}
