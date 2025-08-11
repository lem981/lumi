using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Text;
using System.IO;

namespace Lumini.WebServices.Logic
{
    public class Notificacion
    {         
        /// <summary>
        /// Notifico en cambio de estado
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        public static void Notificar(object idMaterialAcademico)
        {
            string _encendido = System.Configuration.ConfigurationSettings.AppSettings["HABILITAR_NOTIFICACIONES"];
            if (_encendido.Equals("0"))
                return;

            List<string> contactos = GetContatos(idMaterialAcademico);

            SendMail(contactos, "Notificación cambio de estado Lumini.", GetBody(idMaterialAcademico));            
        }

        /// <summary>
        /// Retono el dataset con el historico de la db
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <returns></returns>
        static DataSet GetHistorico(object idMaterialAcademico)
        {
            DataSet _ds = new DataSet();
            SqlCommand _sqlCommand = new SqlCommand();
            _sqlCommand.Connection = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["Connection String"].ConnectionString);

            try
            {
                SqlParameter[] _sqlparam = new SqlParameter[1];

                _sqlparam[0] = new SqlParameter("@idMaterialAcademico", SqlDbType.Int);
                _sqlparam[0].Value = idMaterialAcademico;

                _sqlCommand.CommandType = CommandType.StoredProcedure;
                _sqlCommand.CommandText = "HistoricoEstados_Get_Sp";
                _sqlCommand.Parameters.AddRange(_sqlparam);

                SqlDataAdapter _sqlAdapter = new SqlDataAdapter(_sqlCommand);
                _sqlAdapter.Fill(_ds);
            }
            catch
            {
                throw;
            }
            finally
            {
                _sqlCommand.Connection.Close();
            }
            return _ds;
        }

        /// <summary>
        /// Envio los mails
        /// </summary>
        /// <param name="contactos"></param>
        /// <param name="Asunto"></param>
        /// <param name="body"></param>
        static void SendMail(List<string> contactos, string Asunto, string body)
        {
            MailMessage _mail = new MailMessage();
            _mail.IsBodyHtml = true;

            foreach (string _str in contactos)
                _mail.To.Add(_str);

            _mail.Subject = Asunto;
            _mail.Body = body;

            SmtpClient _smtp = new SmtpClient();
            _smtp.Send(_mail);          

        }

        static string GetBody(object idMaterial)
        {
            DataTable _dt = GetHistorico(idMaterial).Tables[0];

            if (_dt.Rows.Count == 0)
                return string.Empty;

            string _result = string.Empty;
            string _tableContenido = string.Empty;
            string _contenido = "<tr><td class=\"tdContenido\">{0}</td><td class=\"tdContenido\" style=\"width:50px;\">{1}</td><tr>";
            string _titulo = string.Empty;


            //Armo el encabezado de la tabla con el titulo
            _titulo = string.Format("<tr><td class=\"Titulo\" colspan=\"2\">{0}<br> código: {1} <br> Titulo: {2}</td></tr>", "Titulo", _dt.Rows[0]["Codigo"].ToString(), _dt.Rows[0]["Titulo"].ToString());
            

            //Armo el contenido del data table
            foreach (DataRow row in _dt.Rows )
                _tableContenido += string.Format(_contenido, row["Observaciones"].ToString(), row["descripcion"].ToString());


            _result = BodyTemplate().Replace("{0}", _titulo).Replace("{1}", _tableContenido);

            return _result;
        }

        /// <summary>
        /// Cargo el tamplate del Body
        /// </summary>
        /// <returns></returns>
        static string BodyTemplate()
        {
            string _result = string.Empty;

            StreamReader _reader = new StreamReader(System.Configuration.ConfigurationManager.AppSettings["PLANTILLAS_PATH"]);
            
             _result = string.Format("{0} {1}", _reader.ReadLine(), _reader.ReadToEnd());

             _reader.Close();

            return _result;
        }

        /// <summary>                                
        /// Retono los contactos
        /// </summary>
        /// <param name="idMaterial"></param>
        /// <returns></returns>                         
        static List<string> GetContatos(object idMaterial)
        {
            List<string> _lresult = new List<string>();

            DataTable _dt = GetHistorico(idMaterial).Tables[1];
                                                                
            if(_dt.Rows.Count == 0 )
            {
                Exception _newEx = new Exception("No se encontraron mail para enviar");
                _newEx.Source = "Notificacion Cambio de estado";
                throw _newEx;
            }

            _lresult.Add(_dt.Rows[0][0].ToString());

            foreach(DataRow row in _dt.Rows)
            {
                if(!row[1].ToString().Equals(string.Empty))
                    _lresult.Add(row[1].ToString());
            }

            return _lresult;
        }
    }
}
