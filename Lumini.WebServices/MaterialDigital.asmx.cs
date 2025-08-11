using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.Script.Serialization;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;

namespace Lumini.WebServices
{
    /// <summary>
    /// Descripción breve de MaterialDigital
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio Web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class MaterialDigital : System.Web.Services.WebService
    {

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetProgramas(string adNickName)
        {
             var destinatario = GetDestinatario(adNickName);
             List<Option> opciones = new EnvioFrontEndManager().GetProgramas(destinatario);
             return new JavaScriptSerializer().Serialize(opciones);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetProgramasEnCalidad(string adNickName)
        {
            var destinatario = GetDestinatario(adNickName);
            List<Option> opciones = new EnvioFrontEndManager().GetProgramasEnCalidad(destinatario);
            return new JavaScriptSerializer().Serialize(opciones);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetModulos(string adNickName, int idPrograma)
        {
            var destinatario = GetDestinatario(adNickName);
            List<Option> opciones = new EnvioFrontEndManager().GetModulos(destinatario, idPrograma);
            return new JavaScriptSerializer().Serialize(opciones);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetModulosEnCalidad(string adNickName, int idPrograma)
        {
            var destinatario = GetDestinatario(adNickName);
            List<Option> opciones = new EnvioFrontEndManager().GetModulosEnCalidad(destinatario, idPrograma);
            return new JavaScriptSerializer().Serialize(opciones);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetMaterias(string adNickName, int idPrograma, int idModulo)
        {
            var destinatario = GetDestinatario(adNickName);
            List<Option> opciones = new EnvioFrontEndManager().GetMaterias(destinatario, idPrograma, idModulo);
            return new JavaScriptSerializer().Serialize(opciones);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetMateriasEnCalidad(string adNickName, int idPrograma, int idModulo)
        {
            var destinatario = GetDestinatario(adNickName);
            List<Option> opciones = new EnvioFrontEndManager().GetMateriasEnCalidad(destinatario, idPrograma, idModulo);
            return new JavaScriptSerializer().Serialize(opciones);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetCronograma(int idPrograma, int idModulo, int idMateria, DateTime fechaIni, bool avanzar)
        {
            BloqueListaFrontEnd bloques = new BloqueFrontEndManager().GetCronograma(idPrograma, idModulo, idMateria, fechaIni, avanzar);
            return new JavaScriptSerializer().Serialize(bloques);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetListByFecha(int idPrograma, int idModulo, int idMateria, DateTime fecha,string culture)
        {
            BloqueListaFrontEnd bloques = new BloqueFrontEndManager().GetListado(idPrograma, idModulo, idMateria, fecha,culture);
            return new JavaScriptSerializer().Serialize(bloques);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetListByIdBloque(int idPrograma, int idModulo, int idMateria, int idBloque,string culture)
        {
            BloqueListaFrontEnd bloques = new BloqueFrontEndManager().GetListado(idPrograma, idModulo, idMateria, idBloque,culture);
            return new JavaScriptSerializer().Serialize(bloques);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetList(int idPrograma, int idModulo, int idMateria,string culture)
        {
            BloqueListaFrontEnd bloques = new BloqueFrontEndManager().GetListado(idPrograma, idModulo, idMateria,culture);
            return new JavaScriptSerializer().Serialize(bloques);
        }

        [WebMethod]
        public string LogInDatabase(List<LogDescargas> logDescargas)
        {
            var message=string.Empty;
            try
            {
                new LogManager().InsertLogDownload(logDescargas);
            }
            catch (Exception ex)
            {
                message=ex.Message;
            }
            return message;
        }

        private Destinatario GetDestinatario(string adNickName)
        {
            var destinatario = new Destinatario();
            destinatario.ADNickName = adNickName;
            return destinatario;
        }
    }
}
