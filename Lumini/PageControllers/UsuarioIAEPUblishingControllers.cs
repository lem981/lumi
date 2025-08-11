using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Text;

namespace Lumini.PageControllers
{
    public class UsuarioIAEPUblishingControllers : PaginaAbstracta
    {
        /// <summary>
        /// Genera los scripts para los intellisense
        /// </summary>
        /// <param name="ctrolClientID"></param>
        internal string LlenarFiltroNombre(object ctrolClientID, DataSet ds)
        {
            string _values = string.Empty;
            string _availableTags = "availableTags";

            switch (ctrolClientID.ToString().Replace("ctl00_body_", string.Empty))
            { 
                case "txtNombresTags":
                    if (ds.Tables[0].Rows.Count>0) 
                        _values = ds.Tables[0].Rows[0][0].ToString();

                    _availableTags = "availableTagsN";
                    break;
                 
                case "txtApellidoTags":
                    if (ds.Tables[1].Rows.Count>0) 
                        _values = ds.Tables[1].Rows[0][0].ToString();
                    _availableTags = "availableTagsA";
                    break;

                case "txtEmailTags":
                    if (ds.Tables[2].Rows.Count > 0)
                        _values = ds.Tables[2].Rows[0][0].ToString();
                    _availableTags = "availableTagsM";
                    break;               
            }

            StringBuilder srt = new StringBuilder();
            srt.Append("$(function() {var " + _availableTags + " = [");
            srt.Append(_values.Substring(0, (_values.Length - 1)));
            srt.Append("];$(\"#" + ctrolClientID.ToString() + "\").autocomplete({max: 10,source: " + _availableTags  +"});});");


            return srt.ToString();
        }
    }
}
