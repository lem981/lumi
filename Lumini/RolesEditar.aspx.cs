using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;

namespace Lumini
{
    public partial class RolesEditar : PaginaAbstracta
    {
        int ROL_ID
        {
            get { return (Request.QueryString["id"] == null) ? 0 : int.Parse(Request.QueryString["id"]); }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            btnCancelar.Click += new EventHandler(btnCancelar_Click);
            btnAceptar.Click += new EventHandler(btnAceptar_Click);

            if (!IsPostBack)
            {
                if (!ROL_ID.Equals(0))
                    txtNombre.Text = (new BusinessLogic.RolManager()).Get(ROL_ID).Nombre;

                CargarGrilla();  
            }
        }

        void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                #region < Obtengo la lista de funciones seleccionadas >

                List<Funcion> _lfSel = new List<Funcion>();
                List<Funcion> _lfDsel = new List<Funcion>();
                foreach (GridViewRow r in grdFuncion.Rows)
                    if (((CheckBox)r.FindControl("chHabilita")).Checked)
                        _lfSel.Add((new BusinessLogic.FuncionManager()).Get(int.Parse(((HiddenField)r.FindControl("hid")).Value.ToString())));
                    else
                        _lfDsel.Add((new BusinessLogic.FuncionManager()).Get(int.Parse(((HiddenField)r.FindControl("hid")).Value.ToString())));

                #endregion

                #region < Obtengo el rol >

                Rol _rol = new Rol();
                if (!ROL_ID.Equals(0))
                    _rol = (new BusinessLogic.RolManager()).Get(ROL_ID);

                _rol.Nombre = txtNombre.Text;

                #endregion

                (new BusinessLogic.RolManager()).AsignarRolFuncion(_rol, _lfSel, _lfDsel);

                Response.Redirect("/Roles.aspx");
            }
            catch (Exception ex)
            {
                MostrarAlerta(ex.Message);
                BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), BusinessLogic.Enumeraciones.Procesos.Alta, BusinessLogic.Enumeraciones.Modulos.RolesEdicion);
            }
        }

        void btnCancelar_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Roles.aspx");
        }

        void CargarGrilla()
        {
            grdFuncion.DataSource = (new BusinessLogic.FuncionManager()).GetDtFuncionByRol(ROL_ID);
            grdFuncion.DataBind(); 
        }
    }
}
