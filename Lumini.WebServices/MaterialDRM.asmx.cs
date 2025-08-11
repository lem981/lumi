using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessLogic;


namespace Lumini.WebServices
{
    /// <summary>
    /// Summary description for MaterialDRM
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]

    [ScriptService]
    public class MaterialDRM : System.Web.Services.WebService
    {
        
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public bool Login(string adNickName, string password)
        {
            if ((new UsuarioFrontEndDRMManager()).Login(adNickName, password))
                return true;

            return (new UsuarioIAEPublishingManager()).Login(adNickName, password);
        }
       
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public bool LoginWithUserName(string adNickName)
        {
            if ((new UsuarioFrontEndDRMManager()).Login(adNickName))
                return true;

            return (new UsuarioIAEPublishingManager()).Login(adNickName);
        }
        
       [WebMethod]
       [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
       public bool SendMailRecoveryPassword(string mail)
       {
           return (new DestinatarioFrontEndDRMManager()).SendMailRecoveryPassword(mail);
       }
   
       [WebMethod]
       [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
       public List<Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd> GetAllEnviosDRM(string adNickName)
       {
           return (new EnvioDRMFrontEndManager()).GetAllEnviosDRM(adNickName);
       }
         
      [WebMethod]
      [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
      public List<Lumini.BusinessEntities.EnviosDRM.MaterialDRMFrontEnd> GetEnvioDRMMateriales(int envioId)
      {
          return (new MaterialDRMFrontEndManager()).GetList(envioId);
      }

      [WebMethod]
      [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
      public List<Lumini.BusinessEntities.EnviosDRM.MaterialDRMFrontEnd> GetEnvioDRMMaterialesAdjuntos(int envioId)
      {
          return (new MaterialAdjuntoDRMFrontEndManager()).GetList(envioId);
      }

      [WebMethod]
      [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
      public Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd GetEnvioById(int envioId)
      {
          return (new EnvioDRMFrontEndManager()).Get(envioId); 
      }
        
      [WebMethod]
      [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
      public byte[] GeneraPDFconMarcaAgua(int envioId, int materialId, string username, bool isAcademico, string _marcaIAE, string _marcaGenerica, string _marcaProfesor, string _marcaParticular, string _marcaMiembro, string _marcaAustral, string _marcaInstitucion, string _marcaOrganizacion)
      {
          Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd envio  = new Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd();
          Lumini.BusinessEntities.EnviosDRM.MaterialDRM material    = new Lumini.BusinessEntities.EnviosDRM.MaterialDRM();
          Lumini.BusinessEntities.EnviosDRM.UsuarioDRM usuario      = new Lumini.BusinessEntities.EnviosDRM.UsuarioDRM();
          Lumini.BusinessEntities.UsuarioIAEPublishing usuarioP     = new Lumini.BusinessEntities.UsuarioIAEPublishing();

          envio = (new EnvioDRMFrontEndManager()).Get(envioId);
          

          if (isAcademico)
          {
              if (!envio.isPublishing)
              {
                  usuario   = (new UsuarioDRMManager()).Get(username);
                  material  = (new MaterialDRMManager()).GetByID(materialId);
                  return EnvioDRMFrontEndManager.GeneraPDFconMarcaAgua(envio, material, usuario, false, _marcaIAE, _marcaGenerica);
              }
              else 
              {
                  usuarioP = (new UsuarioIAEPublishingManager()).GetByUsuarioLoggin(username);
                  material = (new MaterialDRMManager()).GetByID(materialId);
                  return EnvioDRMFrontEndManager.GeneraPDFconMarcaAgua(envio, material, usuarioP, envio.Destinatarios[0].Institucion, envio.Destinatarios[0].ParaUso, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion,  _marcaOrganizacion);
              }
          }
          else 
          {
              usuario   = (new UsuarioDRMManager()).Get(username);
              material  = (new MaterialAdjuntoDRMManager()).Get(materialId);
              return EnvioDRMFrontEndManager.GeneraPDFconMarcaAgua(envio, material, usuario, true, _marcaIAE, _marcaGenerica);
          }

      }

      [WebMethod]
      public string LogInDatabase(List<Lumini.BusinessEntities.EnviosDRM.LogDescargasDRM> logDescargas)
      {
          var message = string.Empty;
          try
          {
              new LogDRMManager().InsertLogDownload(logDescargas);
          }
          catch (Exception ex)
          {
              message = ex.Message;
          }
          return message;
      }
     

    }
}
