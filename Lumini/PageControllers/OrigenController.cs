using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections;
using System.Collections.Generic;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Security;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessEntities;

namespace Lumini.PageControllers
{
    public class OrigenController : PaginaAbstracta
    {

        public string ValorBooleano(object sender) {
            string valor = "No";
            if (sender.ToString() != string.Empty)
            {
                if (Convert.ToBoolean(sender.ToString()))
                    valor = "Si";
            }
            return valor;
        }

        public bool VisualizarEditar(object sender)
        {
            if (PermitirEditar())
            {
                if (sender.ToString() != string.Empty)
                {
                    return !WebConfigEntity.GetValueByKay(KEYs.ID_ORIGEN_IAE).Equals(sender.ToString());
                }
                return false;
            }
            return false;
        }

        public bool VisualizarEliminar(object sender)
        {
            if (PermitirEliminar())
            {
                if (sender.ToString() != string.Empty)
                {
                    return !WebConfigEntity.GetValueByKay(KEYs.ID_ORIGEN_IAE).Equals(sender.ToString());
                }
                return false;
            }
            return false;
        }

    }
}
