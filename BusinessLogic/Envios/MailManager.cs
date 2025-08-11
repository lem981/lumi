using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Xml;

namespace Lumini.BusinessLogic.Envios
{
    public class MailManager
    {
        private string direccionXML_usuarioNuevo        = ConfigurationSettings.AppSettings["MAIL_ENVIO_USUARIO_NUEVO"];
        private string direccionXML_usuarioExistente    = ConfigurationSettings.AppSettings["MAIL_ENVIO_USUARIO_EXISTENTE"];
        private string direccionXML_GDC_ES              = ConfigurationSettings.AppSettings["MAIL_ENVIO_GESTION_CAMBIO_ES"];
        private string direccionXML_GDC_EN              = ConfigurationSettings.AppSettings["MAIL_ENVIO_GESTION_CAMBIO_EN"];
        private string direccionXML_GDC_CV_ES           = ConfigurationSettings.AppSettings["MAIL_ENVIO_GESTION_CAMBIO_CV_ES"];
        private string direccionXML_GDC_CV_EN           = ConfigurationSettings.AppSettings["MAIL_ENVIO_GESTION_CAMBIO_CV_EN"];
        private string direccionXML_usuarioNuevoCV      = ConfigurationSettings.AppSettings["MAIL_ENVIO_USUARIO_NUEVO_CV"];
        private string direccionXML_usuarioExistenteCV  = ConfigurationSettings.AppSettings["MAIL_ENVIO_USUARIO_EXISTENTE_CV"];
        private string direccionXML_usuarioNuevoDRM                 = ConfigurationSettings.AppSettings["MAIL_ENVIO_USUARIO_NUEVO_DRM"];
        private string direccionXML_usuarioExistenteDRM             = ConfigurationSettings.AppSettings["MAIL_ENVIO_USUARIO_EXISTENTE_DRM"];
        private string direccionXML_usuarioExistenteDRMPublishing   = ConfigurationSettings.AppSettings["MAIL_ENVIO_USUARIO_PUBLISHING_EXISTENTE_DRM"];
        private string direccionXML_RecoveryPasswordDRM             = ConfigurationSettings.AppSettings["MAIL_ENVIO_DRM_RECOVERY_PASSWORD"];


        public bool IsCampusVirtual { get; set; }

        public string GetHead(bool usuarioNuevo)
        {
            XmlNodeList head = getXML(usuarioNuevo).GetElementsByTagName("head");
            return head[0].InnerText;
        }

        public string GetBody(bool usuarioNuevo)
        {
            XmlNodeList body = getXML(usuarioNuevo).GetElementsByTagName("body");
            return body[0].InnerText;
        }

        //DRM
        public string GetHeadDRM(bool usuarioNuevo)
        {
            XmlNodeList head = getXMLDRM(usuarioNuevo).GetElementsByTagName("head");
            return head[0].InnerText;
        }

        //DRM
        public string GetBodyDRMPublishing(bool usuarioNuevo)
        {
            XmlNodeList body = getXMLDRMPublishing(usuarioNuevo).GetElementsByTagName("body");
            return body[0].InnerText;
        }

        //DRM
        public string GetHeadDRMPublishing(bool usuarioNuevo)
        {
            XmlNodeList head = getXMLDRMPublishing(usuarioNuevo).GetElementsByTagName("head");
            return head[0].InnerText;
        }

        //DRM
        public string GetBodyDRM(bool usuarioNuevo)
        {
            XmlNodeList body = getXMLDRM(usuarioNuevo).GetElementsByTagName("body");
            return body[0].InnerText;
        }


        //Recovery Pasword DRM
        public string GetHeadRecoveryPasswordDRM()
        {
            XmlNodeList head = getXMLRecoveryPasswordDRM().GetElementsByTagName("head");
            return head[0].InnerText;
        }

        //Recovery Pasword DRM
        public string GetBodyRecoveryPasswordDRM()
        {
            XmlNodeList body = getXMLRecoveryPasswordDRM().GetElementsByTagName("body");
            return body[0].InnerText;
        }

        #region GDC ES

        private XmlDocument getXML_GDC_ES()
        {
            XmlDocument xDoc = new XmlDocument();
            if(IsCampusVirtual)
                xDoc.Load(direccionXML_GDC_CV_ES);
            else
                xDoc.Load(direccionXML_GDC_ES);
            return xDoc;
        }

        public string GetHeaderGDC_ES()
        {

            XmlNodeList body = getXML_GDC_ES().GetElementsByTagName("header");
            return body[0].InnerText;
        }

        public string GetBodyGDC_ES(string tagname)
        {
            XmlNodeList body = getXML_GDC_ES().GetElementsByTagName(tagname);
            return body[0].InnerText;
        }

        public string GetFooterGDC_ES()
        {
            XmlNodeList body = getXML_GDC_ES().GetElementsByTagName("footer");
            return body[0].InnerText;
        }
        #endregion GDC ES


        #region GDC EN

        private XmlDocument getXML_GDC_EN()
        {
            XmlDocument xDoc = new XmlDocument();
            if(IsCampusVirtual)
                xDoc.Load(direccionXML_GDC_CV_EN);
            else
                xDoc.Load(direccionXML_GDC_EN);
            return xDoc;
        }

        public string GetHeaderGDC_EN()
        {
            XmlNodeList body = getXML_GDC_EN().GetElementsByTagName("header");
            return body[0].InnerText;
        }

        public string GetBodyGDC_EN(string tagname)
        {
            XmlNodeList body = getXML_GDC_EN().GetElementsByTagName(tagname);
            return body[0].InnerText;
        }
        public string GetFooterGDC_EN()
        {
            XmlNodeList body = getXML_GDC_EN().GetElementsByTagName("footer");
            return body[0].InnerText;
        }

        #endregion GDC EN


        public string GetHeadCV(bool usuarioNuevo)
        {
            XmlNodeList head = getXMLCV(usuarioNuevo).GetElementsByTagName("head");
            return head[0].InnerText;
        }

        public string GetBodyCV(bool usuarioNuevo)
        {
            XmlNodeList body = getXMLCV(usuarioNuevo).GetElementsByTagName("body");
            return body[0].InnerText;
        }

        private XmlDocument getXMLCV(bool usuarioNuevo)
        {
            XmlDocument xDoc = new XmlDocument();
            if (usuarioNuevo)
            {
                xDoc.Load(direccionXML_usuarioNuevoCV);
            }
            else
            {
                xDoc.Load(direccionXML_usuarioExistenteCV);
            }


            return xDoc;
        }

        private XmlDocument getXML(bool usuarioNuevo)
        {
            XmlDocument xDoc = new XmlDocument();
            if (usuarioNuevo) 
            {
                xDoc.Load(direccionXML_usuarioNuevo); 
            } 
            else 
            {
                xDoc.Load(direccionXML_usuarioExistente);
            }
            
            
            return xDoc;
        }

        private XmlDocument getXMLDRM(bool usuarioNuevo)
        {
            XmlDocument xDoc = new XmlDocument();
            if (usuarioNuevo)
            {
                xDoc.Load(direccionXML_usuarioNuevoDRM);
            }
            else
            {
                xDoc.Load(direccionXML_usuarioExistenteDRM);
            }


            return xDoc;
        }

        private XmlDocument getXMLDRMPublishing(bool usuarioNuevo)
        {
            XmlDocument xDoc = new XmlDocument();
          
            xDoc.Load(direccionXML_usuarioExistenteDRMPublishing);
            
            return xDoc;
        }


        private XmlDocument getXMLRecoveryPasswordDRM()
        {
            XmlDocument xDoc = new XmlDocument();
           
            xDoc.Load(direccionXML_RecoveryPasswordDRM);
          
            return xDoc;
        }

    }
}
