using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;

namespace Lumini.Controles.MaterialDigital
{
    public partial class GrillaUsuarios : System.Web.UI.UserControl
    {
        public GridView UsuariosGridview 
        {
            get 
            {
                return this.grid;
            }
        }

        public List<Usuario> Usuarios
        {
            get
            {
                if (Session["UsuariosVerificacion"] == null)
                    return new List<Usuario>();
                return (List<Usuario>)Session["UsuariosVerificacion"];
            }
            set
            {
                Session["UsuariosVerificacion"] = value;
            }
        }

        public void RefreshData()
        {
            grid.DataSource = this.Usuarios;
            grid.DataBind();

        }

        
        
    }
}