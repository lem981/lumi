using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini.BusinessEntities.Envios;
using System.Net;
using System.IO;

namespace Lumini.Controles.MaterialDigital
{
    public partial class GrillaMaterialEnClase : System.Web.UI.UserControl
    {
        private const string OPEN_FILE_CMD="openFile";
        public void RefreshData()
        {

            mainRepeater.DataSource = this.MainDataSource.GetBloquesPorFechaEnClase().Where(b=>b.Bloques.Any(bl=>bl.Actividades.Any(a=>a.MaterialesEnClase.Count()>0)));
            mainRepeater.DataBind();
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

        protected void Page_Load(object sender, EventArgs e)
        {
           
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

        

        protected string BuildUrl(object IdSiplac) {
            string url = null;
            if (IdSiplac != null)
            {
                url = "/MaterialDigitalMostrarArchivo.aspx?"+"op=original&id=" + IdSiplac.ToString();

            }
            else {
                url = string.Empty;
            }
            return url;
        }

        protected string TruncarLabel(object text, int c)
        {
            if (text != null)
            {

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

        protected string BuildTextProfesores(object profesores, object materiales)
        {
            var m = (List<Material>)materiales;
            var p = (List<Profesor>)profesores;
            string text = string.Empty;
            if (m.Count > 0)
            {
                text = "Profesores: ";
                foreach (var prof in p)
                {

                    text += prof.Nombre.Trim() + " " + prof.Apellido.Trim() + "- ";
                }
            }

            if (!String.IsNullOrEmpty(text))
            {
                text=text.TrimEnd().TrimEnd('-');
            }

            return text;
        }

        protected bool CheckSinMaterial(object actividades)
        {
            var a = (List<Actividad>)actividades;
            return !a.Any(ac => ac.MaterialesEnClase.Any());
        }
    }
}