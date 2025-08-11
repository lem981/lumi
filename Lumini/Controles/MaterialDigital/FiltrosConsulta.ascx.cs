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
    public partial class FiltrosConsulta : System.Web.UI.UserControl
    {
        private SiplacManager _siplacService = new SiplacManager();
        private EnvioManager _envioManager = new EnvioManager();
        private EstadoManager _estadoManager = new EstadoManager();

        public bool ProgramaElectivo
        {
            get
            {
                return Convert.ToBoolean(ViewState["ElectivaConsulta"]);
            }
            set
            {
                ViewState["ElectivaConsulta"] = value;
            }
        }

        public int ProgramaId
        {
            get
            {
                return Convert.ToInt32(ViewState["ProgramaIdConsulta"]);
            }
            set
            {
                ViewState["ProgramaIdConsulta"] = value;
            }
        }

        public int ModuloId
        {
            get
            {
                return Convert.ToInt32(ViewState["ModuloIdConsulta"]);
            }
            set
            {
                ViewState["ModuloIdConsulta"] = value;
            }
        }

        public delegate void VisualizarButtonClicked(FiltroEnvioWrapper filtros);
        public event VisualizarButtonClicked OnVisualizarButtonClicked;
        protected void btnVisualizar_Click(object sender, EventArgs e)
        {
                       
                if (OnVisualizarButtonClicked != null)
                {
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
                        Materia = ddlMateria.SelectedItem.Text,
                        EstadoId = Convert.ToInt32(ddlEstado.SelectedValue),
                        EnvioId = String.IsNullOrEmpty(txtIdEnvio.Text) ? 0 : Convert.ToInt32(txtIdEnvio.Text),
                        FechaCreacion = txtFechaFiltro.Text

                    };
                    OnVisualizarButtonClicked(Filtros);
                }
                       
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlLinea.DataSource = _siplacService.GetLineaProgramas();
                ddlLinea.DataBind();
                ddlLinea.Items.Insert(0, new ListItem("Seleccionar Línea de Programa", "0"));
            }
        }

        protected void ddlLinea_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.ClearDdlPrograma();
            this.ClearDdlEdicion();
            this.ClearDdlModulo();
            this.ClearDdlMateria();
            this.ClearDdlEstado();
            
            if (ddlLinea.SelectedIndex != 0)
            {
                ddlTipoPrograma.Enabled = true;
                ddlTipoPrograma.DataSource = _siplacService.GetTipoProgramas(Convert.ToInt32(ddlLinea.SelectedValue));
                ddlTipoPrograma.DataBind();
                ddlTipoPrograma.Items.Insert(0, new ListItem("Seleccionar Tipo de Programa", "0"));

            }
            else
            {
                this.ClearDdlTipoPrograma();
            }
        }



        protected void ddlTipoPrograma_SelectedIndexChanged(object sender, EventArgs e)
        {

            this.ClearDdlPrograma();
            this.ClearDdlEdicion();
            this.ClearDdlModulo();
            this.ClearDdlMateria();
            this.ClearDdlEstado();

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

        protected void ddlEdicion_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            this.ClearDdlModulo();
            this.ClearDdlMateria();
            this.ClearDdlEstado();
            if (ddlEdicion.SelectedIndex != 0)
            {
                ddlPrograma.Enabled = true;
                ddlPrograma.DataSource = _siplacService.GetProgramas(Convert.ToInt32(ddlLinea.SelectedValue), Convert.ToInt32(ddlTipoPrograma.SelectedValue), Convert.ToInt32(ddlEdicion.SelectedValue));
                ddlPrograma.DataBind();
                ddlPrograma.Items.Insert(0, new ListItem("Seleccionar Programa", "0"));

            }
            else
            {
                this.ClearDdlPrograma();

            }
        }

        protected void ddlPrograma_SelectedIndexChanged(object sender, EventArgs e)
        {

            
            this.ClearDdlMateria();
            this.ClearDdlEstado();

            if (ddlPrograma.SelectedIndex != 0)
            {
                ddlModulo.Enabled = true;
                var programaSplit = ddlPrograma.SelectedValue.Split('|');
                this.ProgramaId = Convert.ToInt32(programaSplit[0]);
                this.ProgramaElectivo = Convert.ToBoolean(programaSplit[1]);


                ddlModulo.DataSource = _siplacService.GetModulos(this.ProgramaId);
                ddlModulo.DataBind();
                ddlModulo.Items.Insert(0, new ListItem("Seleccionar Módulo", "0"));


            }
            else
            {
                this.ProgramaElectivo = false;
                this.ProgramaId = 0;
                this.ClearDdlModulo();

            }
        }

        

        protected void ddlModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            this.ClearDdlEstado();
            if (ddlModulo.SelectedIndex != 0)
            {
                var moduloSplit = ddlModulo.SelectedValue.Split('|');
                this.ModuloId = Convert.ToInt32(moduloSplit[0]);

                if (this.ProgramaElectivo)
                {
                    ddlMateria.Enabled = true;
                    ddlMateria.DataSource = _siplacService.GetMaterias(Convert.ToInt32(this.ModuloId));
                    ddlMateria.DataBind();
                    ddlMateria.Items.Insert(0, new ListItem("Seleccionar Materia", "0"));
                    
                }
                else
                {
                    ddlEstado.Enabled = true;
                    ddlEstado.DataSource = _estadoManager.GetEstados(Convert.ToInt32(ddlLinea.SelectedValue), this.ProgramaId, Convert.ToInt32(ddlEdicion.SelectedValue), this.ModuloId, Convert.ToInt32(ddlMateria.SelectedValue), String.IsNullOrEmpty(txtFechaFiltro.Text) ? (DateTime?) null : Convert.ToDateTime(txtFechaFiltro.Text));
                    ddlEstado.DataBind();
                    ddlEstado.Items.Insert(0, new ListItem("Seleccionar Estado", "0"));
                    this.ClearDdlMateria();
                    
                }
            }
        }

        protected void ddlMateria_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (ddlModulo.SelectedIndex != 0)
            {   
                ddlEstado.Enabled = true;
                if(String.IsNullOrEmpty(txtFechaFiltro.Text))
                {
                    ddlEstado.DataSource = _estadoManager.GetEstados(Convert.ToInt32(ddlLinea.SelectedValue), this.ProgramaId, Convert.ToInt32(ddlEdicion.SelectedValue), this.ModuloId, Convert.ToInt32(ddlMateria.SelectedValue), null);
               
                }else{
                    ddlEstado.DataSource = _estadoManager.GetEstados(Convert.ToInt32(ddlLinea.SelectedValue), this.ProgramaId, Convert.ToInt32(ddlEdicion.SelectedValue), this.ModuloId, Convert.ToInt32(ddlMateria.SelectedValue), Convert.ToDateTime(txtFechaFiltro.Text));
                }
                 ddlEstado.DataBind();
                 ddlEstado.Items.Insert(0, new ListItem("Seleccionar Estado", "0"));
            }
            else
            {
                ddlEstado.Enabled = false;
            }
        }

        private void ClearDdlTipoPrograma()
        {
            ddlTipoPrograma.Items.Clear();
            ddlTipoPrograma.Items.Insert(0, new ListItem("Seleccionar Tipo de Programa", "0"));
            ddlTipoPrograma.Enabled = false;
            
        }
        protected void ClearDdlPrograma()
        {
            ddlPrograma.Items.Clear();
            ddlPrograma.Items.Insert(0, new ListItem("Seleccionar Programa", "0"));
            ddlPrograma.Enabled = false;
            this.ProgramaId = 0;
            this.ProgramaElectivo = false;
            

        }
        protected void ClearDdlEdicion()
        {
            ddlEdicion.Items.Clear();
            ddlEdicion.Items.Insert(0, new ListItem("Seleccionar Edición", "0"));
            ddlEdicion.Enabled = false;
            
        }

        protected void ClearDdlModulo()
        {
            ddlModulo.Items.Clear();
            ddlModulo.Items.Insert(0, new ListItem("Seleccionar Módulo", "0"));
            ddlModulo.Enabled = false;
            this.ModuloId = 0;
            
        }

        protected void ClearDdlMateria()
        {
            ddlMateria.Items.Clear();
            ddlMateria.Items.Insert(0, new ListItem("Seleccionar Materia", "0"));
            ddlMateria.Enabled = false;
        }

        protected void ClearDdlEstado() {
            ddlEstado.Items.Clear();
            ddlEstado.Items.Insert(0, new ListItem("Seleccionar Estado", "0"));
            ddlEstado.Enabled = false;
        }

        //protected void txtIdEnvio_TextChanged(object sender, EventArgs e)
        //{
        //    txtFechaValidator.Enabled = String.IsNullOrEmpty(txtIdEnvio.Text);
        //}

        //protected void btnHidden_Click(object sender, EventArgs e)
        //{
        //    string selectedDate = hdnField.Value;
        //    txtEnvioValidator.Enabled = String.IsNullOrEmpty(selectedDate);
        //}
        
    }
}