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
using Lumini.BusinessLogic.Log;

namespace Lumini.PageControllers
{
    public class PedidosPublishingController : PaginaAbstracta
    {

        #region Mensajes campos obligatorios

        public const string CAMPOS_OBLIGATORIOS = "Debe completar los campos obligatorios";

        #endregion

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

        static void ValidarCamposObligatorios(PedidoIAEPublishing pedido, object estado, object facturado, object nroFactura) {
            String campos = String.Empty;

            if (estado == null || estado.ToString() == ControlManager.ComboValorExtra)
                campos += "Estado, ";
            if (facturado == null || facturado.ToString() == ControlManager.ComboValorExtra)
                campos += "Facturado, ";

            if (campos.Length > 0)
            {
                campos = campos.Remove(campos.Length - 2);
                throw new Exception(CAMPOS_OBLIGATORIOS + ": " + campos);
            }
        }

        public static void Facturar(int idPedido, string nroFactura, bool facturado)
        {
            if (!facturado)
            {
                PedidoIAEPublishingManager pedidoMan = new PedidoIAEPublishingManager();
                PedidoIAEPublishing pedido = pedidoMan.Get(idPedido);
                if (pedido != null)
                {
                    pedido.Facturado = true;
                    pedido.NroFactura = nroFactura;
                    pedidoMan.Update(pedido);
                }
            }
        }

        public static void Save(PedidoIAEPublishing pedido, object estado, object facturado, object nroFactura) {
            ValidarCamposObligatorios(pedido, estado, facturado, nroFactura);
            pedido.IdEstadoPedido = Convert.ToInt32(estado.ToString());
            pedido.Facturado = Convert.ToBoolean(facturado.ToString());
            pedido.NroFactura = nroFactura.ToString();

            (new PedidoIAEPublishingManager()).Update(pedido);
        }

    }
}
