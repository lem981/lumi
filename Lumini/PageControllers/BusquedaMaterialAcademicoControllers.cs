using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;

namespace Lumini.PageControllers
{
    public class BusquedaMaterialAcademicoControllers: PaginaAbstracta
    {
                
        public string AreaAcademicaTextButon(object descripcion)
        {
            return descripcion.ToString();
        }

        public bool visualizarDelete(object sender)
        {
            if (sender.ToString().Equals("0"))
                return false;

            return true;
        }

        public void visulaizarRelacionar(object grdMaterialAcademico )
        {
            if (Request.QueryString[EnumQueryStringPatameters.busquedaasignacion.ToString()] == null)
            {
                foreach (object _o in ((GridView)grdMaterialAcademico).Columns)
                {
                    switch (_o.GetType().ToString())
                    {
                        case "System.Web.UI.WebControls.TemplateField":
                            if (((TemplateField)_o).HeaderText.Equals("Asignar"))
                                ((TemplateField)_o).Visible = false;
                            break;
                    }
                }
            }   
        }

        public void visualizarLinkCodigo(object grdMaterialAcademico)
        {
            if (Request.QueryString[EnumQueryStringPatameters.busquedaasignacion.ToString()] != null)
            {
                foreach (object _o in ((GridView)grdMaterialAcademico).Rows)
                {
                    LinkButton lnk = ((GridViewRow)_o).FindControl("lnk") as LinkButton;
                    lnk.Enabled = false;
                }
            }              
        }

        public bool visualizarReintentar(object estado)
        {
            if (Request.QueryString[EnumQueryStringPatameters.busquedaasignacion.ToString()] != null)
                return false;

            if (estado.ToString().Equals(EnumEstadosDeProcesos.Estados.Sin_Estado.ToString().Replace("_", " ")))
                return true;

            return false;
        }

        /// <summary>
        /// Controlo la funcion ver mas de la busqueda refinada
        /// </summary>
        /// <param name="grid"></param>
        /// <param name="label"></param>
        internal void VerMas(object grid, object label)
        {
            if (((DataTable)((GridView)grid).DataSource).Rows.Count > 4)
                ((LinkButton)label).Visible = true;
            else
                ((LinkButton)label).Visible = false;
        }        
        
    }

    public class FiltroEntity
    {
        public int Id
        { get; set; }

        public string Descripcion
        { get; set; }

        public string Categoria
        { get; set; }

        public static FiltroEntity NewFiltroEntity(int id, string descripcion, string Categoria)
        {
            FiltroEntity _new = new FiltroEntity();
            _new.Id = id;
            _new.Descripcion = descripcion;
            _new.Categoria = Categoria;

            return _new;
        }        
    }

    public class FitroEntityHeader {

        public string Descripcion
        { get; set; }

        public static FitroEntityHeader NewFitroEntityHeader(string descripcion)
        {
            FitroEntityHeader _new = new FitroEntityHeader();
            _new.Descripcion = descripcion;

            return _new;
        }
    }
}
