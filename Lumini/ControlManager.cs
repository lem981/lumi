using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using Telerik.Web.UI;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic;
using System.DirectoryServices;
using System.DirectoryServices.ActiveDirectory;

namespace Lumini
{

    /// <summary>
    /// Administra los estado de los controles
    /// Ej: Seguridad, Estados.
    /// </summary>
    public class ControlManager
    {

        public enum ComboElementoExtra
        {
            Seleccione, 
            Vacio,
            Todos,
            NoAplica
        }

        public static string ComboValorExtra = WebConfigEntity.GetValueByKay(KEYs.VALOR_COMBOS_SIN_SELECCION).ToString();


        /// <summary>
        /// Controla el menú Principal de la aplicación
        /// </summary>
        /// <param name="PrincipalMenu"></param>
        public static void Menu(RadMenu principalMenu,string userName)
        {
            string _notWrite = HttpContext.Current.Request.Url.AbsolutePath.Replace("/", string.Empty).Replace("pageRefreshOnLoad", string.Empty);
            _notWrite = _notWrite.Replace("/", string.Empty);
            //Cargo el primer nivel
            foreach (Funcion _f in MenuManager.GetFuncionTopMenu(userName,_notWrite))
            {
                Telerik.Web.UI.RadMenuItem _tMenu = new Telerik.Web.UI.RadMenuItem();
                _tMenu.Value = _f.Id.ToString();
                _tMenu.Text = _f.Nombre;          
               
                //Cargo el segundo nivel
                foreach (Funcion _fs in MenuManager.GetFuncionItemMenu(_f.Id, userName,_notWrite))
                {                     
                    Telerik.Web.UI.RadMenuItem __tMenu = new Telerik.Web.UI.RadMenuItem(_fs.Nombre,_fs.Referencia);

                    ///Cargo el tercer nivel
                    foreach (Funcion __fs in MenuManager.GetFuncionItemMenu(_fs.Id, userName,_notWrite))
                    {
                        Telerik.Web.UI.RadMenuItem ___tMenu = new Telerik.Web.UI.RadMenuItem(__fs.Nombre, __fs.Referencia);

                        //Cargo el cuarto nivel
                        foreach(Funcion ___fs in MenuManager.GetFuncionItemMenu(__fs.Id,userName,_notWrite))
                            ___tMenu.Items.Add((new RadMenuItem(___fs.Nombre,___fs.Referencia)));

                        __tMenu.Items.Add(___tMenu);
                    }

                    _tMenu.Items.Add(__tMenu);
                }

                principalMenu.Items.Add(_tMenu); 
            }
        }

        #region Combos


        //Llenar combo: se indica objeto combo, dataSource, campo de id y campo de texto
        public static void LlenarCombo(DropDownList ddl, object ds, string valueField, string textField)
        {
            LlenarCombo(ddl, ds, valueField, textField, ComboElementoExtra.Seleccione, ComboValorExtra);
        }

        //Llenar combo: se indica objeto combo, dataSource, campo de id, campo de texto y valor extra (ver enum ComboValorExtra). Valor inicial default: ComboValorExtra
        public static void LlenarCombo(DropDownList ddl, object ds, string valueField, string textField, ComboElementoExtra elementoExtra)
        {
            LlenarCombo(ddl, ds, valueField, textField, elementoExtra, ComboValorExtra);
        }

        //Llenar combo: se indica objeto combo, dataSource, campo de id, campo de texto y valor inicial. Valor extra default: ComboValorExtra
        public static void LlenarCombo(DropDownList ddl, object ds, string valueField, string textField, string valorInicial)
        {
            LlenarCombo(ddl, ds, valueField, textField, ComboElementoExtra.Seleccione, valorInicial);
        }

        //Llenar combo: se indica objeto combo, dataSource, campo de id, campo de texto, valor extra (ver enum ComboValorExtra) y valor inicial
        public static void LlenarCombo(DropDownList ddl, object ds, string valueField, string textField, ComboElementoExtra elementoExtra, string valorInicial)
        {
            try
            {
                ddl.DataSource = ds;
                ddl.DataValueField = valueField;
                ddl.DataTextField = textField;
                ddl.DataBind();

                // Acá agrego el item extra
                AgregarElementoExtraCombo(ddl, elementoExtra);
                ddl.SelectedValue = ComboValorExtra;
                if (valorInicial != string.Empty) ddl.SelectedValue = valorInicial;
            }
            catch (Exception ex)
            {
                BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Consulta, Modulos.MaterialesAcademicos);
                throw ex;
            }
        }


        // Se llena el combo con los elementos pasados como parametro. Estos llegan separados por coma: los valores y luego los textos.
        public static void LlenarCombo(DropDownList ddl, string elementosValores, string elementosTextos)
        {
            LlenarCombo(ddl, elementosValores, elementosTextos, ComboElementoExtra.Seleccione, ComboValorExtra);
        }

        // Se llena el combo con los elementos pasados como parametro. Estos llegan separados por coma: los valores y luego los textos.
        public static void LlenarCombo(DropDownList ddl, string elementosValores, string elementosTextos, ComboElementoExtra elementoExtra)
        {
            LlenarCombo(ddl, elementosValores, elementosTextos, elementoExtra, ComboValorExtra);
        }

        // Se llena el combo con los elementos pasados como parametro. Estos llegan separados por coma: los valores y luego los textos.
        public static void LlenarCombo(DropDownList ddl, string elementosValores, string elementosTextos, string valorInicial)
        {
            LlenarCombo(ddl, elementosValores, elementosTextos, ComboElementoExtra.Seleccione, valorInicial);
        }

        // Se llena el combo con los elementos pasados como parametro. Estos llegan separados por coma: los valores y luego los textos
        public static void LlenarCombo(DropDownList ddl, string elementosValores, string elementosTextos, ComboElementoExtra elementoExtra, string valorInicial)
        {

            string[] valoresSeparados = elementosValores.Split(',');
            string[] textosSeparados = elementosTextos.Split(',');
            if (valoresSeparados.Count() != textosSeparados.Count())
                throw new Exception("Error al llenar el combo, la cantidad de valores de los elementos no coincide con los nombres de los elementos.");
            ListItemCollection coleccion = new ListItemCollection();
            for (int i = 0; i < valoresSeparados.Count(); i++)
                coleccion.Add(new ListItem(textosSeparados[i], valoresSeparados[i]));

            ddl.DataSource = coleccion;
            ddl.DataValueField = "Value";
            ddl.DataTextField = "Text";
            ddl.DataBind();
            // Acá agrego el item extra
            AgregarElementoExtraCombo(ddl, elementoExtra);
            if (valorInicial != string.Empty) ddl.SelectedValue = valorInicial;
        }

        // Agrega un elemento extra al combo pasado como parametro, con el tipo de elemento extra indicado
        static void AgregarElementoExtraCombo(DropDownList ddl, ComboElementoExtra elementoExtra)
        {
            // Acá agrego el item extra
            ListItem itemExtra = new ListItem();
            itemExtra.Value = ComboValorExtra;
            switch (elementoExtra)
            {
                case ComboElementoExtra.Seleccione:
                    itemExtra.Text = WebConfigEntity.GetValueByKay(KEYs.COMBO_SELECCIONE);
                    break;
                case ComboElementoExtra.Vacio:
                    itemExtra.Text = WebConfigEntity.GetValueByKay(KEYs.COMBO_VACIO);
                    break;
                case ComboElementoExtra.Todos:
                    itemExtra.Text = WebConfigEntity.GetValueByKay(KEYs.COMBO_TODOS);
                    break;
                case ComboElementoExtra.NoAplica:
                    itemExtra.Text = WebConfigEntity.GetValueByKay(KEYs.COMBO_NO_APLICA);
                    break;
                default:
                    itemExtra.Text = WebConfigEntity.GetValueByKay(KEYs.COMBO_VACIO);
                    break;
            }
            ddl.Items.Insert(0, itemExtra);
        }


        /*
        
        //Llenar combo: se indica objeto combo, dataSource, campo de id, campo de texto, id extra y texto extra
        public static void LlenarCombo(DropDownList ddl, object ds, string valueField, string textField, string valueFieldExtra, string textFieldExtra)
        {
            LlenarCombo(ddl, ds, valueField, textField);
            ddl.Items.Insert(0, (new ListItem(textFieldExtra, valueFieldExtra)));
        }

        //Llenar combo: se indica objeto combo, dataSource, campo de id, campo de texto, id extra, texto extra y valor inicial
        public static void LlenarCombo(DropDownList ddl, object ds, string valueField, string textField, string valueFieldExtra, string textFieldExtra, string valorInicial)
        {
            LlenarCombo(ddl, ds, valueField, textField, valueFieldExtra, textFieldExtra);
            if (valorInicial != string.Empty) ddl.SelectedValue = valorInicial;
        }

        */


        #endregion
        #region Listas

        //Llenar lista: se indica objeto lista, dataSource, campo de id y campo de texto
        public static void LlenarLista(ListBox lst, object ds, string valueField, string textField)
        {
            lst.DataSource = ds;
            lst.DataValueField = valueField;
            lst.DataTextField = textField;
            lst.DataBind();
        }


        #endregion
        #region Grillas


        //Llenar grilla: se indica objeto Grilla, dataSource
        public static void LlenarGrilla(GridView grd, object ds)
        {
            grd.DataSource = ds;
            grd.DataBind();
        }

        #endregion

        public static bool? ComboToBool(DropDownList combo)
        {
            return (combo.SelectedValue == null || combo.SelectedValue.ToString() == ControlManager.ComboValorExtra) ? null : (bool?)Convert.ToBoolean(combo.SelectedValue);
        }
    }
}
