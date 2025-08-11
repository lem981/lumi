using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using System.Data;
using System.IO;

namespace Lumini.DataAccess.Envios
{
    public class ImportadorExcelDataAccess
    {

        /// <summary>
        /// Retorno el dataset desde el xls
        /// </summary>
        /// <param name="documentName"></param>
        /// <returns></returns>
        public DataTable GetDocumentoXLS(string filename)
        {
            DataSet _ds = new DataSet();
            System.Data.OleDb.OleDbConnection x = new System.Data.OleDb.OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filename + ";Extended Properties='Excel 8.0;HDR=Yes;IMEX=1'");
            System.Data.OleDb.OleDbCommand _oconn = new System.Data.OleDb.OleDbCommand();
            try
            {
                if (!File.Exists(filename))
                    throw new Exception(string.Format("No se encontro el archivo {0}", filename));

                _oconn.Connection = x;
                _oconn.CommandType = CommandType.Text;
                _oconn.CommandText = "select * from [Hoja1$]";
                _oconn.Connection.Open();

                System.Data.OleDb.OleDbDataAdapter _adapter = new System.Data.OleDb.OleDbDataAdapter(_oconn);
                _adapter.Fill(_ds);
            }
            catch (Exception exp)
            {
                throw;
            }
            finally
            {
                _oconn.Connection.Close();
                if (File.Exists(filename))
                    File.Delete(filename);
            }

            return _ds.Tables[0];
        }
    }
}
