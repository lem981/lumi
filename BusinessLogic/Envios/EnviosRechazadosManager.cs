using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Security;
using System.IO;
using Lumini.DataAccess.Envios;
using System.DirectoryServices;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Xml;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{

    public class EnviosRechazadosManager
    {
        private string XML_Aviso_Envio_Rechazado = ConfigurationSettings.AppSettings["XML_Aviso_Envio_Rechazado"];

        public string GetHead(string tag)
        {
            XmlNodeList head = getXML().GetElementsByTagName(tag);
            return head[0].InnerText;
        }

        public string GetFooter()
        {
            XmlNodeList footer = getXML().GetElementsByTagName("footer");
            return footer[0].InnerText;
        }

        public string GetBody(string tag)
        {
            XmlNodeList body = getXML().GetElementsByTagName(tag);
            return body[0].InnerText;
        }

        private XmlDocument getXML()
        {
            XmlDocument xDoc = new XmlDocument();
            xDoc.Load(XML_Aviso_Envio_Rechazado);

            return xDoc;
        }
    }
}
