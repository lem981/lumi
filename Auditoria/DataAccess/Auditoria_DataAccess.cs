using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Reflection;

namespace Auditoria.DataAccess
{
    class Auditoria_DataAccess
    {
        public void AuditoriaInsert(object oAuditoria)
        {
            string _parameters = string.Empty;
            foreach (PropertyInfo _info in oAuditoria.GetType().GetProperties()) 
            {
                if(!_info.Name.ToUpper().Equals("ID"))
                    _parameters += string.Format("{0}|", oAuditoria.GetType().GetProperty(_info.Name).GetValue(oAuditoria, null).ToString());
            }

            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("AuditoriaNegocio_Ins_sp", _parameters.Substring(0, _parameters.Length - 1).Split(char.Parse("|")));
        }
    }
}
