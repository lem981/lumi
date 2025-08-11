using System;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Web.Services;
using Lumini.BusinessLogic.Envios;
using Lumini.DataAccess.Envios;

namespace Lumini.WebServices
{
    /// <summary>
    /// Descripción breve de IntegracionCampus
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [ToolboxItem(false)]
    // Para permitir que se llame a este servicio Web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class IntegracionCampus : WebService
    {
        private readonly NotificacionGestionDeCambioManager _notificacionGestionDeCambioManager = new NotificacionGestionDeCambioManager();

        [WebMethod]
        public string ObtenerNotificacionGestionDeCambio(int idPrograma, int idModulo, int idMateria, DateTime fechaNotificacion)
        {
            var notificacion = _notificacionGestionDeCambioManager.ObtenerNotificacionGestionDeCambio(idPrograma, idModulo, idMateria, fechaNotificacion);
            if (notificacion == null || notificacion.Tables.Count.Equals(0) || notificacion.Tables[0].Rows.Count.Equals(0)) return string.Empty;

            var isCampusVirtual = Convert.ToBoolean(notificacion.Tables[0].Rows[0]["CampusVirtual"]);
            var stream = new StringBuilder();

            stream.Append(Convert.ToString(notificacion.Tables[0].Rows[0]["NOTIFICACION"]));

            //Remueve la imagen del logo del principio del body de la notificacion.
            var viejoSrcLogo = string.Format("<img src=cid:{0} />", ConfigurationManager.AppSettings["ID_IMAGEN_MAIL"]);
            stream.Replace(viejoSrcLogo, "");

            //Remueve el footer con el mensaje propio de un mail de la notificación.
            var envios = new SincroCampusDataAccess().GetEnvios(idPrograma, idModulo, idMateria);

            if (envios != null && envios.Any())
            {
                var mailManager = new MailManager { IsCampusVirtual = isCampusVirtual };
                var footerEs = mailManager.GetFooterGDC_ES();
                var footerEn = mailManager.GetFooterGDC_EN();

                if (envios.First().TipoPrograma.ToUpper().Equals("EMBA"))
                {
                    footerEs = footerEs.Replace("|PUESTO|", "Ejecutiva del Programa");
                    footerEn = footerEn.Replace("|PUESTO|", "Program's Executive");
                }
                else
                {
                    footerEs = footerEs.Replace("|PUESTO|", "Asistente del Programa");
                    footerEn = footerEn.Replace("|PUESTO|", "Program's Assistant");
                }
                stream.Replace(footerEs, "").Replace(footerEn, "");
            }

            //Agrego cierre del mail
            stream.Append("</br>");
            stream.Append(ConfigurationManager.AppSettings["CIERRE_NOTIFICACION"]);
            stream.Append("</br></br>");
            stream.Append(ConfigurationManager.AppSettings["SALUDO_NOTIFICACION"]);
            stream.Append("</div>");

            return stream.ToString();
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetListBloques(int idPrograma, int idModulo, int idMateria)
        {
            var bloqueLista = SincroCampusManager.GetBloqueLista(idPrograma, idModulo, idMateria);
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };

            return serializer.Serialize(bloqueLista);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetMateriasPorModulo(int idPrograma, int idModulo)
        {
            var data = SincroCampusManager.GetMateriasPorModulo(idPrograma, idModulo).ToList();
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };

            return serializer.Serialize(data);
        }
        
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetBloquesPorMateria(int idPrograma, int idModulo, string materia, string area)
        {
            var bloqueLista = SincroCampusManager.GetBloquesPorMateria(idPrograma, idModulo, materia, area);
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };

            return serializer.Serialize(bloqueLista);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetFileBloque(int idEnvio, int idBloque, string version)
        {
            string tituloArchivo;
            var file = SincroCampusManager.GetZipBloque(idEnvio, idBloque, version, out tituloArchivo);
            var result = new {IdBloque = idBloque, Titulo = tituloArchivo, Archivo = file};
            var serializer = new JavaScriptSerializer {MaxJsonLength = Int32.MaxValue};

            return serializer.Serialize(result);
        }

        [WebMethod]
        public bool ExistenEnviosDelPrograma(int idPrograma, int? idModulo, int? idMateria)
        {
            return SincroCampusManager.ExistenEnvios(idPrograma, idModulo, idMateria);
        }

        [WebMethod]
        public bool ExisteEnvioEnviado(int idPrograma, int idModulo, int? idMateria)
        {
            return SincroCampusManager.ExisteEnvioEnviado(idPrograma, idModulo, idMateria);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetEnvio(int idPrograma, int idModulo)
        {
            var envio = SincroCampusManager.GetEnvio(idPrograma, idModulo);
            var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };

            return serializer.Serialize(envio);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string GetMaterialExtracurricularPorModulo(int idPrograma, int idModulo)
        {
            var data        = SincroCampusManager.GetMaterialExtracurricularPorModulo(idPrograma, idModulo);
            var serializer  = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };

            return serializer.Serialize(data);
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public byte[] GetPDFHorarioModulo(int idPrograma, int idModulo)
        {
            byte[] data = SincroCampusManager.GetPDFHorarioModulo(idPrograma, idModulo);
          //  var serializer = new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue };

            return data;
        }


    }
}
