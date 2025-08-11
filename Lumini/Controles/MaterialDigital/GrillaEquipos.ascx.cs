using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using Telerik.Web.UI;
using AjaxControlToolkit;
using System.IO;
using System.Net;
using System.Configuration;
using Newtonsoft.Json;

namespace Lumini.Controles.MaterialDigital
{
    public partial class GrillaEquipos : System.Web.UI.UserControl,INamingContainer
    {

        private ZipManager _zipManager = new ZipManager();

        public void RefreshData() 
        {
            mainRepeater.DataSource = this.MainDataSource.GetBloquesPorFecha();
            mainRepeater.DataBind();
            

        }

        public bool HabilitarMateriales
        {
            get
            {
                if (Session["HabilitarMateriales"] == null)
                {
                    Session["HabilitarMateriales"] = false;
                }
                return Convert.ToBoolean(Session["HabilitarMateriales"]);
            }
            set
            {
                Session["HabilitarMateriales"] = value;
            }
        }

        protected bool EdicionHabilitada()
        {
            return HabilitarMateriales;
        }

        public Envio MainDataSource
        {
            get
            {
                if (Session["mainDataSource"] == null)
                {
                    Session["mainDataSource"] = new Envio();
                }
                return Session["mainDataSource"] as Envio;
            }
            set
            {
                Session["mainDataSource"] = value;
            }
        }
        protected string GetTurno(int turno)
        {
            string t = string.Empty;
            switch (turno)
            {
                case 1:
                    t = "Mañana de Programa";
                    break;
                case 2:
                    t = "Mañana";
                    break;
                case 3:
                    t = "Mediodía";
                    break;
                case 4:
                    t = "Tarde";
                    break;
                case 5:
                    t = "Tarde de Programa";
                    break;
            }
            return t;
        }

        //Propiedades Edit
        public int NewEditIndex
        {
            get
            {
                if (Session["gridNewEditIndex"] == null)
                {
                    Session["gridNewEditIndex"] = -1;
                }
                return (int)Session["gridNewEditIndex"];
            }
            set
            {
                Session["gridNewEditIndex"] = value;
            }
        }

        public string NewEditGridId
        {
            get
            {
                if (Session["gridNewEditGridId"] == null)
                {
                    Session["gridNewEditGridId"] = String.Empty;
                }
                return Session["gridNewEditGridId"].ToString();
            }
            set
            {
                Session["gridNewEditGridId"] = value;
            }
        }

        //Propiedades Attachment 
        public string AttachmentRow {
            get 
            {
                if (Session["attachmentRowId"] == null)
                {
                    Session["attachmentRowId"] = String.Empty;
                }
                return Session["attachmentRowId"].ToString();
            }
            set 
            {
                Session["attachmentRowId"] = value;
            }
        }

        public string AttachmentGrid {
            get
            {
                if (Session["attachmentGrid"] == null)
                {
                    Session["attachmentGrid"] = String.Empty;
                }
                return Session["attachmentGrid"].ToString();
            }
            set
            {
                Session["attachmentGrid"] = value;
            }
        }

      
        
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (!IsPostBack) { 
                this.AttachmentGrid = null;
                this.AttachmentRow = null;
                
                NewEditGridId = null;
                NewEditIndex = -1;

            }
            
        }

        protected void GridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
            var grid = sender as GridView;
            this.NewEditIndex = e.NewEditIndex;
            this.NewEditGridId = grid.ClientID;

            RefreshData();
           
            
        }
        
        protected void actividadesRepeater_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
       
            var grid = e.Item.FindControl("grid") as ListView;
            var ltpbutton = e.Item.FindControl("lbTipoBloque") as LinkButton;
            ltpbutton.Visible = false;
            grid.DataSource = this.MainDataSource.Equipos;
            grid.DataBind();

            //***********
            var bloq = e.Item.DataItem as Bloque;

            string key = String.Empty;
            var bloquesForFecha = this.MainDataSource.GetBloquesPorFecha().ToList();
            foreach (var bloquePorFecha in bloquesForFecha)
            {
                foreach (var bloque in bloquePorFecha.Bloques)
                {
                    if (bloq == bloque)
                    {
                        key = bloquesForFecha.IndexOf(bloquePorFecha).ToString();
                        key += "|" + bloquePorFecha.Bloques.IndexOf(bloque);
                        break;
                    }
                }
                if (key != string.Empty)
                    break;
            }

            var keyParts = key.Split("|".ToCharArray());
            int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
            int bloqueIndex = Convert.ToInt32(keyParts[1]);

            string equipos = this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo;
            List<string> json = new List<string>();
            this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo = "";

            var tipobloque = this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).TipoBloque.ToUpper();
            if (tipobloque == "REGULAR")
            {
                //seteo link button tipo bloque
                ltpbutton.CssClass = "btn btn-labeled btn-primary";
                ltpbutton.Text = "<span class=\"btn-label\"><i class=\"glyphicon glyphicon-bookmark\"></i></span> REGULAR";
                ltpbutton.Visible = true;
            }
            else if (tipobloque == "VIRTUAL")
            {
                //seteo link button tipo bloque
                ltpbutton.CssClass = "btn btn-labeled btn-info";
                ltpbutton.Text = "<span class=\"btn-label\"><i class=\"glyphicon glyphicon glyphicon-cloud\"></i></span> VIRTUAL";
                ltpbutton.Visible = true;

            }
            else
            {
                //seteo link button tipo bloque
                ltpbutton.CssClass = "btn btn-labeled btn-warning";
                ltpbutton.Text = "<span class=\"btn-label\"><i class=\"glyphicon glyphicon glyphicon-certificate\"></i></span> " + tipobloque;
                ltpbutton.Visible = true;
            }

            foreach (ListViewItem row in grid.Items)
            {
                var lbutton = row.Controls[1] as LinkButton;
                
                if (String.IsNullOrEmpty(this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).TipoBloque))
                    this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).TipoBloque = "REGULAR";

                if (this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).TipoBloque.ToUpper() == "REGULAR")
                {
                   
                    //seteo link button equipos
                    lbutton.Visible = true;
                    if (!String.IsNullOrEmpty(equipos) && equipos.Contains(lbutton.CommandName))
                    {
                        lbutton.CssClass = "btn btn-labeled btn-success";
                        lbutton.Text = "<span class=\"btn-label\"><i class=\"glyphicon glyphicon-ok\"></i></span>" + lbutton.CommandName;

                        json.Add(lbutton.CommandName);

                        this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo = JsonConvert.SerializeObject(json);
                    }
                    else
                    {
                        lbutton.CssClass = "btn btn-labeled btn-default";
                        lbutton.Text = "<span class=\"btn-label\"><i class=\"glyphicon glyphicon-user\"></i></span>" + lbutton.CommandName;
                    }

                }
                else
                {
                    lbutton.Visible = false;
                }

                lbutton.CommandArgument = key;
            }
              

        }

        protected void grid_ItemCommand(object sender, ListViewCommandEventArgs e)
        {

            LinkButton b = e.Item.Controls[1] as LinkButton;
            var keyParts = e.CommandArgument.ToString().Split("|".ToCharArray());
            int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
            int bloqueIndex = Convert.ToInt32(keyParts[1]);

            if (b.CssClass.Contains("btn-default"))
            {
                //Agregar equipo
                b.CssClass = "btn btn-labeled btn-success";
                b.Text = "<span class=\"btn-label\"><i class=\"glyphicon glyphicon-ok\"></i></span>" + e.CommandName;


                if (!String.IsNullOrEmpty(this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo))
                {
                    List<string> json = JsonConvert.DeserializeObject<List<string>>(this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo);
                    json.Add(e.CommandName);

                    this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo = JsonConvert.SerializeObject(json);
                }
                else
                {
                    List<string> listequipo = new List<string>();
                    listequipo.Add(e.CommandName);
                    this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo = JsonConvert.SerializeObject(listequipo);
                }
               
            }
            else
            {
                //Eliminar equipo
                b.CssClass = "btn btn-labeled btn-default";
                b.Text = "<span class=\"btn-label\"><i class=\"glyphicon glyphicon-user\"></i></span>" + e.CommandName;

                if (!String.IsNullOrEmpty(this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo))
                {
                    List<string> json = JsonConvert.DeserializeObject<List<string>>(this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo);
                    json.Remove(e.CommandName);

                    this.MainDataSource.GetBloquesPorFecha().ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Equipo = JsonConvert.SerializeObject(json);
                }
                
            }
        }

        /*protected void gridMateriales_dataBound(object sender, EventArgs e) {
            var grid = sender as GridView;
            if (this.MainDataSource.IdEnvio != -1)
            {
                if (!String.IsNullOrEmpty(grid.Attributes["dataKey"]))
                {
                    var keyParts = grid.Attributes["dataKey"].Split("|".ToCharArray());
                    int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
                    int bloqueIndex = Convert.ToInt32(keyParts[1]);
                    int actividadIndex = Convert.ToInt32(keyParts[2]);

                    var bloquesPorFecha = this.MainDataSource.GetBloquesPorFecha();
                    
                    foreach (GridViewRow row in grid.Rows)
                    {
                        var material = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnCarpeta.ElementAt(row.RowIndex);
                        
                        if (material.EnEliminacion)
                        {
                            row.ForeColor = System.Drawing.Color.Red;
                        }
                        if (material.EnAgregacion) {
                            row.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                }
                
            }
        }
    
        
        protected bool CheckGCImageVisible(object enAgregacion, object enEliminacion) {
            return Convert.ToBoolean(enEliminacion) || Convert.ToBoolean(enAgregacion);
        }
        protected void SaveButton_Click(object sender, ImageClickEventArgs e)
        {
            var imageButton = sender as ImageButton;
            var grid = imageButton.Parent.Parent.Parent.Parent as GridView;

            if (!String.IsNullOrEmpty(grid.Attributes["dataKey"]))
            {
                var keyParts = grid.Attributes["dataKey"].Split("|".ToCharArray());
                int bloquePorFechaIndex = Convert.ToInt32(keyParts[0]);
                int bloqueIndex = Convert.ToInt32(keyParts[1]);
                int actividadIndex = Convert.ToInt32(keyParts[2]);

                var bloquesPorFecha = this.MainDataSource.GetBloquesPorFecha();
                var material = bloquesPorFecha.ElementAt(bloquePorFechaIndex).Bloques.ElementAt(bloqueIndex).Actividades.ElementAt(actividadIndex).MaterialesEnCarpeta.ElementAt(this.NewEditIndex);

                TextBox tb2 = (TextBox)grid.Rows[grid.EditIndex].FindControl("txtLink");

                material.LinkSingleClick = tb2.Text;

                this.NewEditGridId = String.Empty;
                this.NewEditIndex = -1;

                this.RefreshData();

            }
        }
         */
        protected void CancelButton_Click(object sender, ImageClickEventArgs e)
        {
            this.NewEditGridId = String.Empty;
            this.NewEditIndex = -1;
            this.RefreshData();
        }
      
        protected string FormatBloqueFecha(DateTime value)
        {
            return string.Format("{0:dddd, dd \\de MMMM \\de yyyy}", value);
        }
       
        protected string TruncarLabel(object text,int c) {
            if (text != null) {
                
                if (text.ToString().Length > c)
                {
                    return text.ToString().Remove(c) + "...";
                }
                else
                {
                    return text.ToString();
                }
            }
            return string.Empty;
        }

        protected bool CheckSinMaterial(object actividades) {
            var a = (List<Actividad>)actividades;
            return !a.Any(ac => ac.MaterialesEnCarpeta.Any());
        }
    }
}
