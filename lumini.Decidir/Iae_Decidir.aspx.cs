using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Text;
using System.IO;

namespace lumini.Decidir
{
    public partial class Iae_Decidir : System.Web.UI.Page
    {
        

        protected void Page_Load(object sender, EventArgs e)
        {   
            try
            {
                DecidirManager.Manager _ma = new DecidirManager.Manager(Request.Params);                                
            }
            catch (Exception ex)
            {
                string LOG_PATH = ConfigurationSettings.AppSettings["PATH_ERROR"];
                if (File.Exists(LOG_PATH))
                {
                    StreamReader _stRead = new StreamReader(LOG_PATH);
                    IList<string> _str = new List<string>();
                    string _linea;
                    while ((_linea = _stRead.ReadLine()) != null)
                        _str.Add(_linea);

                    _stRead.Close();

                    StreamWriter _writerFile = new StreamWriter(LOG_PATH);
                    foreach (string _s in _str)
                        _writerFile.WriteLine(_s);

                    _writerFile.WriteLine(string.Format("Fecha:{0}; Error:{1}\n", DateTime.Now.ToString(), ex.Message));
                    _writerFile.Close();
                }
                else
                {
                    TextWriter _sr = new StreamWriter(LOG_PATH);
                    _sr.WriteLine(string.Format("Fecha:{0}; Error:{1}", DateTime.Now.ToString(), ex.Message));
                    _sr.Close();
                }
            }
        }

        string parameterValue(DecidirParameter param)
        {
            return ConfigurationSettings.AppSettings[param.ToString()];
        }

        enum DecidirParameter
        {
            Moneda,
            ValidacionDomicilio,
            FechaHora,
            CodAutorizacion,
            Cuotas,
            ValidaFechaNac,
            ValidaNroDoc,
            Titular,
            Monto,
            EmailComprador,
            ValidaNroPuerta,
            ValidaTipoDoc,
            NroOperacion,
            Resultado,
            Tarjeta
        }
    }
}
