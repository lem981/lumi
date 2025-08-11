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
    public class TipoMaterialController : PaginaAbstracta
    {

        /// <summary>
        /// Envia a grabar el tipo de material
        /// </summary>
        /// <param name="materialAcademico"></param>
        protected void Save(TipoMaterial tipoMaterial)
        {
            ValidarCamposObligatorios(tipoMaterial);
            (new TipoMaterialManager()).Update(tipoMaterial);
        }

        /// <summary>
        /// Valido los campos requeridos
        /// </summary>
        /// <param name="persona"></param>
        /// <param name="nombre"></param>
        /// <param name="segundoNombre"></param>
        /// <param name="apellido"></param>
        /// <param name="tipoIdentificacion"></param>
        /// <param name="identificacion"></param>
        /// <param name="cuil"></param>
        /// <param name="academico"></param>
        /// <param name="eMail"></param>
        /// <param name="fechaNacimiento"></param>
        protected void ValidarCamposObligatorios(TipoMaterial tipoMaterial)
        {
            if (tipoMaterial.DescripcionCorta == null || tipoMaterial.DescripcionCorta == string.Empty)
                throw new Exception("La descripción corta es un campo obligatorio");
        }


        public string ValorAmbito(object sender)
        {
            string valor = EmunAmbitosTipoMaterial.No.ToString();
            if (sender.ToString() != string.Empty) {
                if (sender.ToString().Equals(Convert.ToInt32(EmunAmbitosTipoMaterial.No).ToString()))
                {
                    valor = EmunAmbitosTipoMaterial.No.ToString();
                }
                else if (sender.ToString().Equals(Convert.ToInt32(EmunAmbitosTipoMaterial.Si).ToString()))
                {
                    valor = EmunAmbitosTipoMaterial.Si.ToString();
                }
                else if (sender.ToString().Equals(Convert.ToInt32(EmunAmbitosTipoMaterial.No_Obligatorio).ToString()))
                {
                    valor = "No Oblig.";
                }
            }
            return valor;
        }

        public string ValorBooleano(object sender) {
            string valor = EmunAmbitosTipoMaterial.No.ToString();
            if (sender.ToString() != string.Empty)
            {
                if (Convert.ToBoolean(sender.ToString()))
                {
                    valor = EmunAmbitosTipoMaterial.Si.ToString();
                }
                else
                {
                    valor = EmunAmbitosTipoMaterial.No.ToString();
                }
            }
            return valor;
        }

        public string ValorExcluirNovedad(object sender)
        {
            if (sender.ToString().Equals("True"))
                return "Excluye";

            return "No Excluye";
        }
        
    }
}
