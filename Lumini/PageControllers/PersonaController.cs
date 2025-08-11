using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Text;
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
    public class PersonaController : PaginaAbstracta
    {

        #region Mensajes campos obligatorios

        public const string CAMPOS_OBLIGATORIOS = "Debe completar los campos obligatorios";

        #endregion

        /// <summary>
        /// Envia a grabar el material academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        public void Save(Persona persona, object cuil, object nombre, object segundoNombre, object apellido, object tipoDocumento, object documento,
                                object procedencia, object email, object usuarioNT, object academico, object fechaNacimiento, object sexo, object pais, object dear)
        {
            
            ValidarCamposObligatorios(cuil, nombre, segundoNombre, apellido, tipoDocumento, documento,
                                procedencia, email, usuarioNT, academico, fechaNacimiento, sexo, pais);

            persona.PrimerNombre = nombre.ToString();
            persona.SegundoNombre = segundoNombre.ToString();
            persona.Apellidos = apellido.ToString();
            persona.CUIL = cuil.ToString();
            persona.idTipoDocumento = (tipoDocumento == null || tipoDocumento.ToString() == ControlManager.ComboValorExtra) ? null : (int?)Convert.ToInt32(tipoDocumento.ToString());
            persona.Documento = documento.ToString();
            persona.Procedencia = procedencia.ToString();
            persona.Email = email.ToString();
            persona.UsuarioNT = usuarioNT.ToString();
            persona.Academico = (bool)academico;
            persona.FechaNacimiento = (DateTime?)fechaNacimiento;
            persona.Sexo = Convert.ToInt32(sexo.ToString());
            persona.IdPais = Convert.ToInt32(pais.ToString());
            if (dear.ToString() != "0")
                persona.Id_Dear = int.Parse(dear.ToString());

            if (persona.Id > 0)
            {
                (new PersonaManager()).Update(persona);
            }
            else
            {
                persona.SincronismoOk = false;
                (new PersonaManager()).Insert(persona);
                try
                {
                    if (WebConfigEntity.GetValueByKay(KEYs.ACTIVAR_BPM_PERSONA).Equals("1"))
                    {
                        BPM.Manager.AltaPersona(persona, (new SecurityManager()).getUsuarioSinDominio(HttpContext.Current.User.Identity.Name));
                    }
                    persona.SincronismoOk = true;
                    (new PersonaManager()).Update(persona);
                }
                catch (Exception ex)
                {
                    throw new Exception("La persona se ha dado de alta, pero ocurrió un error en la sincronización.");
                }
            }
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
        public void ValidarCamposObligatorios(object cuil, object nombre, object segundoNombre, object apellido, object tipoDocumento, object documento,
                                object procedencia, object email, object usuarioNT, object academico, object fechaNacimiento, object sexo, object pais)
        {
            if (nombre == null || nombre == string.Empty)
                throw new Exception("El nombre es un campo obligatorio");
            if (apellido == null || apellido == string.Empty)
                throw new Exception("El apellido es un campo obligatorio");
            if (sexo == null || sexo.ToString() == ControlManager.ComboValorExtra)
                throw new Exception("El sexo es un campo requerido");
            if (pais == null || pais.ToString() == ControlManager.ComboValorExtra)
                throw new Exception("La nacionalidad es un campo requerido");
            if (tipoDocumento == null || tipoDocumento.ToString() == ControlManager.ComboValorExtra)
                throw new Exception("El tipo de documento es un campo requerido");
            if (documento == null || documento.ToString() == string.Empty)
                throw new Exception("El documento es un campo requerido");
        }

        public bool VisualizarReintentar(object sender)
        {
            bool visualizar = false;
            if (sender.ToString() != string.Empty)
                visualizar = !Convert.ToBoolean(sender.ToString());
            return visualizar;
        }

        public void SetearProcedencia(CheckBox chkAcademico, HtmlInputText txtProcedencia)
        {
            if (chkAcademico.Checked)
            {
                LlenarIntellisenseProcedencia(txtProcedencia);
            }
        }

        void LlenarIntellisenseProcedencia(HtmlInputText txtProcedencia)
        {
            try
            {
                StringBuilder srt = new StringBuilder();
                srt.Append("$(function() {var availableTags = [");
                srt.Append(StringDesdeLista(ListaStringDesdeLista((new OrigenManejador()).GetList())));
                srt.Append("];$(\"#" + txtProcedencia.ClientID + "\").autocomplete({max: 10,source: availableTags});});");
                ScriptManager.RegisterStartupScript(this, this.GetType(), Guid.NewGuid().ToString(), srt.ToString(), true);
            }
            catch (Exception)
            {

                throw;
            }
        }

        //Habría que agregarle un parametro (separador) y utilizarla como una funcion generica
        protected List<string> ListaStringDesdeLista(IList<Origen> listaOrigenes)
        {
            try
            {
                List<string> response = new List<string>();

                foreach (Origen origen in listaOrigenes)
                    response.Add(origen.Descripcion);

                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        //Habría que agregarle un parametro (separador) y utilizarla como una funcion generica
        protected string StringDesdeLista(List<string> lista)
        {
            try
            {
                StringBuilder str = new StringBuilder();
                bool primero = true;
                foreach (string texto in lista)
                {
                    if (primero)
                    {
                        str.Append("\"" + texto + "\"");
                        primero = false;
                    }
                    else
                        str.Append(", \"" + texto + "\"");
                }
                return str.ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CalcularCUIL(TextBox txtDocumento, DropDownList ddlSexo, DropDownList ddlPais, TextBox txtCuil)
        {
            txtCuil.Text = (new PersonaManager()).CrearNumeroCUIL(txtDocumento.Text, ddlSexo.SelectedValue, ddlPais.SelectedValue);
        }

    }
}
