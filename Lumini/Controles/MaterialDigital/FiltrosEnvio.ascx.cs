using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;

namespace Lumini.Controles.MaterialDigital
{
    public partial class FiltrosEnvio : System.Web.UI.UserControl
    {
        private SiplacManager _siplacService = new SiplacManager();
        

        //PROPERTIES PARA EXPONER CONTROLES DEL USER CONTROL A LA PAGINA PRINCIPAL

        public bool BtnGuardarVisible { 
            get { return btnGuardar.Enabled; } 
            set { btnGuardar.Enabled = value; } 
        }


        //PROPERTIES DE DROPDOWNS QUE PERSISTEN EN VIEWSTATE
        public int ModuloId
        {
            get
            {
                return Convert.ToInt32(ViewState["ModuloId"]);
            }
            set
            {
                ViewState["ModuloId"] = value;
            }
        }

        public DateTime ModuloFIM
        {
            get
            {
                return Convert.ToDateTime(ViewState["ModuloFIM"]);
            }
            set
            {
                ViewState["ModuloFIM"] = value;
            }
        }

        public DateTime ModuloFEM
        {
            get
            {
                return Convert.ToDateTime(ViewState["ModuloFEM"]);
            }
            set
            {
                ViewState["ModuloFEM"] = value;
            }
        }

        public bool ProgramaElectivo {
            get{
                return Convert.ToBoolean(ViewState["Electiva"]);
            }
            set{
              ViewState["Electiva"]=value;
            }
        }

        public int ProgramaId
        {
            get
            {
                return Convert.ToInt32(ViewState["ProgramaId"]);
            }
            set
            {
                ViewState["ProgramaId"] = value;
            }
        }

        public bool CampusVirtual
        {
            get
            {
                return (bool)ViewState["CampusVirtual"];
            }
            set
            {
                ViewState["CampusVirtual"] = value;
            }
        }

        public string UrlAulaVirtual
        {
            get
            {
                return (string)ViewState["UrlAulaVirtual"];
            }
            set
            {
                ViewState["UrlAulaVirtual"] = value;
            }
        }
        public string PasswordAulaVirtual
        {
            get
            {
                return (string)ViewState["PasswordAulaVirtual"];
            }
            set
            {
                ViewState["PasswordAulaVirtual"] = value;
            }
        }



        //Delegado que expone el método del botón "mostrar datos"
        public delegate void MostrarButtonClicked(FiltroEnvioWrapper filtros, DateTime ModuloFIM, DateTime ModuloFEM);
        public event MostrarButtonClicked OnMostrarButtonClicked;
        public delegate void GuardarButtonClicked(FiltroEnvioWrapper filtros);
        public event GuardarButtonClicked OnGuardarButtonClicked;
       
        protected void btnMostrar_Click(object sender, EventArgs e)
        {
            if (OnMostrarButtonClicked != null) {

                 var Filtros = new FiltroEnvioWrapper() { TipoProgramaId = Convert.ToInt32(ddlTipoPrograma.SelectedValue), 
                                                         TipoPrograma = ddlTipoPrograma.SelectedItem.Text, 
                                                         LineaProgramaId = Convert.ToInt32(ddlLinea.SelectedValue), 
                                                         LineaPrograma = ddlLinea.SelectedItem.Text, 
                                                         ProgramaId = this.ProgramaId, 
                                                         Programa = ddlPrograma.SelectedItem.Text, 
                                                         EdicionId = Convert.ToInt32(ddlEdicion.SelectedValue), 
                                                         Edicion = ddlEdicion.SelectedItem.Text, 
                                                         ModuloId = this.ModuloId, 
                                                         Modulo = ddlModulo.SelectedItem.Text, 
                                                         MateriaId = Convert.ToInt32(ddlMateria.SelectedValue), 
                                                         Materia = ddlMateria.SelectedItem.Text,
                                                         CampusVirtual = this.CampusVirtual,
                                                         UrlAulaVirtual = this.UrlAulaVirtual,
                                                         PasswordAulaVirtual = this.PasswordAulaVirtual
                };


                OnMostrarButtonClicked(Filtros, this.ModuloFIM, this.ModuloFEM);           
                    
            }
        }

        public void SetValoresDropDowns(string lineaPrograma,string tipoPrograma,string edicion, string programa, string modulo, string materia)
        {
            ddlLinea.SelectedItem.Text = lineaPrograma;
            ddlLinea.Enabled = false;
            ddlTipoPrograma.SelectedItem.Text = tipoPrograma;
            ddlTipoPrograma.Enabled = false;
            ddlEdicion.SelectedItem.Text = edicion;
            ddlEdicion.Enabled = false;
            ddlPrograma.SelectedItem.Text = programa;
            ddlPrograma.Enabled = false;
            ddlModulo.SelectedItem.Text = modulo;
            ddlModulo.Enabled = false;
            ddlMateria.SelectedItem.Text = materia;
            ddlMateria.Enabled = false;

        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (OnGuardarButtonClicked != null) {


                var Filtros = new FiltroEnvioWrapper()
                {
                    TipoProgramaId = Convert.ToInt32(ddlTipoPrograma.SelectedValue),
                    TipoPrograma = ddlTipoPrograma.SelectedItem.Text,
                    LineaProgramaId = Convert.ToInt32(ddlLinea.SelectedValue),
                    LineaPrograma = ddlLinea.SelectedItem.Text,
                    ProgramaId = this.ProgramaId,
                    Programa = ddlPrograma.SelectedItem.Text,
                    EdicionId = Convert.ToInt32(ddlEdicion.SelectedValue),
                    Edicion = ddlEdicion.SelectedItem.Text,
                    ModuloId = this.ModuloId,
                    Modulo = ddlModulo.SelectedItem.Text,
                    MateriaId = Convert.ToInt32(ddlMateria.SelectedValue),
                    Materia = ddlMateria.SelectedItem.Text
                };
                OnGuardarButtonClicked(Filtros);
            }

        }

       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack&& Request.Params["id"]==null) {
                ddlLinea.DataSource = _siplacService.GetLineaProgramas();
                ddlLinea.DataBind();
                ddlLinea.Items.Insert(0, new ListItem("Seleccionar Línea de Programa","0"));
            }
        }

        protected void ddlLinea_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.ClearDdlPrograma();
            this.ClearDdlEdicion();
            this.ClearDdlModulo();
            this.ClearDdlMateria();
            
            if (ddlLinea.SelectedIndex != 0)
            {
                ddlTipoPrograma.Enabled = true;
                ddlTipoPrograma.DataSource =  _siplacService.GetTipoProgramas(Convert.ToInt32(ddlLinea.SelectedValue));
                ddlTipoPrograma.DataBind();
                ddlTipoPrograma.Items.Insert(0, new ListItem("Seleccionar Tipo de Programa", "0"));

                
            }
            else {
                this.ClearDdlTipoPrograma();
                
            }
        }

       

        protected void ddlTipoPrograma_SelectedIndexChanged(object sender, EventArgs e)
        {

            this.ClearDdlPrograma();
            this.ClearDdlModulo();
            this.ClearDdlMateria();

            if (ddlTipoPrograma.SelectedIndex != 0)
            {
                ddlEdicion.Enabled = true;
                ddlEdicion.DataSource = _siplacService.GetEdiciones(Convert.ToInt32(ddlLinea.SelectedValue), Convert.ToInt32(ddlTipoPrograma.SelectedValue));
                ddlEdicion.DataBind();
                ddlEdicion.Items.Insert(0, new ListItem("Seleccionar Edicion", "0"));


            }
            else
            {
                this.ClearDdlEdicion();

            }
        }
        
        protected void ddlPrograma_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            this.ClearDdlMateria();

            if (ddlPrograma.SelectedIndex != 0)
            {
                ddlModulo.Enabled       = true;
                var programaSplit       = ddlPrograma.SelectedValue.Split('|');
                this.ProgramaId         = Convert.ToInt32(programaSplit[0]);
                this.ProgramaElectivo   = Convert.ToBoolean(programaSplit[1]);
                this.CampusVirtual      = Convert.ToBoolean(programaSplit[2]);
                this.UrlAulaVirtual         = programaSplit[3];
                this.PasswordAulaVirtual    = programaSplit[4];

                ddlModulo.DataSource = _siplacService.GetModulos(this.ProgramaId);
                ddlModulo.DataBind();
                ddlModulo.Items.Insert(0, new ListItem("Seleccionar Módulo", "0"));


            }
            else {
                this.ClearDdlModulo();
                
            }
        }

        protected void ddlEdicion_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.ClearDdlModulo();
            this.ClearDdlMateria();
            if (ddlEdicion.SelectedIndex != 0)
            {
                
                ddlPrograma.Enabled = true;
                ddlPrograma.DataSource = _siplacService.GetProgramas(Convert.ToInt32(ddlLinea.SelectedValue), Convert.ToInt32(ddlTipoPrograma.SelectedValue), Convert.ToInt32(ddlEdicion.SelectedValue)); 
                ddlPrograma.DataBind();
                ddlPrograma.Items.Insert(0, new ListItem("Seleccionar Programa", "0"));
                btnMostrar.Enabled = false;
            }
            else {
                this.ClearDdlPrograma();
                
            }
        }

        protected void ddlModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlModulo.SelectedIndex != 0)
            {
                var moduloSplit = ddlModulo.SelectedValue.Split('|');
                this.ModuloId = Convert.ToInt32(moduloSplit[0]);
                this.ModuloFIM = Convert.ToDateTime(moduloSplit[1]);
                this.ModuloFEM = Convert.ToDateTime(moduloSplit[2]);

                if (this.ProgramaElectivo)
                {
                    ddlMateria.Enabled = true;
                    ddlMateria.DataSource = _siplacService.GetMaterias(Convert.ToInt32(this.ModuloId));
                    ddlMateria.DataBind();
                    ddlMateria.Items.Insert(0, new ListItem("Seleccionar Materia", "0"));
                    btnMostrar.Enabled = false;
                }
                else
                {
                    this.ClearDdlMateria();
                    btnMostrar.Enabled = true;
                }
            }
            else {
                this.ClearDdlMateria();
                btnMostrar.Enabled = false;
            }
        }

        protected void ddlMateria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMateria.SelectedIndex != 0)
            {
                btnMostrar.Enabled = true;
            }
            else {
                btnMostrar.Enabled = false;
            }
        }

        private void ClearDdlTipoPrograma()
        {
            ddlTipoPrograma.Items.Clear();
            ddlTipoPrograma.Items.Insert(0, new ListItem("Seleccionar Tipo de Programa", "0"));
            ddlTipoPrograma.Enabled = false;
            btnMostrar.Enabled = false;
        }
        protected void ClearDdlPrograma() {
            ddlPrograma.Items.Clear();
            ddlPrograma.Items.Insert(0, new ListItem("Seleccionar Programa","0"));
            ddlPrograma.Enabled = false;
            btnMostrar.Enabled = false;

        }
        protected void ClearDdlEdicion() {
            ddlEdicion.Items.Clear();
            ddlEdicion.Items.Insert(0, new ListItem("Seleccionar Edición", "0"));
            ddlEdicion.Enabled = false;
            btnMostrar.Enabled = false;
        }

        protected void ClearDdlModulo() {
            ddlModulo.Items.Clear();
            ddlModulo.Items.Insert(0,new ListItem("Seleccionar Módulo","0"));
            ddlModulo.Enabled = false;
            btnMostrar.Enabled = false;
        }

        protected void ClearDdlMateria() {
            ddlMateria.Items.Clear();
            ddlMateria.Items.Insert(0, new ListItem("Seleccionar Materia", "0"));
            ddlMateria.Enabled = false;
        }

        
        
    }
}