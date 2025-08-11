using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Lumini.BusinessEntities;

namespace Lumini.WebServices
{
    /// <summary>
    /// Summary description for Persona_Alta_Edicion
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]iae
    public class Persona_Alta_Edicion : System.Web.Services.WebService
    {

        /// <summary>
        /// Crea la persona dentro del sistema lumini
        /// </summary>
        /// <param name="nombre"></param>
        /// <param name="segundoNombre"></param>
        /// <param name="apellido"></param>
        /// <param name="usuarioNt"></param>
        /// <param name="tipoDocumento"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="isAcademico"></param>
        /// <param name="idSexo"></param>
        /// <param name="idNacionalidad"></param>
        [WebMethod]
        public int AltaPersona(string nombre, string segundoNombre, string apellido, string usuarioNt, int idTipoDocumento, 
                                string numeroDocumento, bool isAcademico, int idSexo, string PaisNombre, string procedencia)
        {
            try
            {
                Persona _nPersona = new Persona();

                Logic.PersonaLogic.Mapping(_nPersona, nombre, segundoNombre, apellido, usuarioNt, idTipoDocumento, numeroDocumento, isAcademico,
                                            idSexo, PaisNombre, procedencia);

                (new PersonaManager()).Insert(_nPersona);

                return _nPersona.Id;
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Alta_Persona, Lumini.BusinessLogic.Enumeraciones.Modulos.WebServices_Persona);
                throw ex;
            }
        }


        /// <summary>
        /// Actuliza los datos de la persona
        /// </summary>
        /// <param name="idLumini"></param>
        /// <param name="nombre"></param>
        /// <param name="segundoNombre"></param>
        /// <param name="apellido"></param>
        /// <param name="usuarioNt"></param>
        /// <param name="idTipoDocumento"></param>
        /// <param name="numeroDocumento"></param>
        /// <param name="isAcademico"></param>
        /// <param name="idSexo"></param>
        /// <param name="idNacionalidad"></param>
        /// <param name="procedencia"></param>
        [WebMethod]
        public void ModificarPersona(int idLumini, string nombre, string segundoNombre, string apellido, string usuarioNt, int idTipoDocumento,
                                string numeroDocumento, bool isAcademico, int idSexo, string PaisNombre, string procedencia)
        {
            try
            {
                Persona _nPersona = (new PersonaManager()).Get(idLumini);

                Logic.PersonaLogic.Mapping(_nPersona, nombre, segundoNombre, apellido, usuarioNt, idTipoDocumento, numeroDocumento, isAcademico,
                                            idSexo, PaisNombre, procedencia);

                (new PersonaManager()).Update(_nPersona);                
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Alta_Persona, Lumini.BusinessLogic.Enumeraciones.Modulos.WebServices_Persona);
                throw ex;
            }
        }

        /// <summary>
        /// Retorno los paises almacenados en lumini
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetAllPais()
        {
            try
            {
                return (new PaisManejador()).GetDataSet();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta_Persona, Modulos.WebServices_Persona);
                throw ex;
            }
        }

        /// <summary>
        /// Retorno los Tipos de documentos almacenados en lumini
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetAllTiposDocumento()
        {
            try
            {
                return (new TipoDocumentoManager()).GetDataSet();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta_Persona, Modulos.WebServices_Persona);
                throw ex;
            }
        }

        /// <summary>
        /// Retorno los origenes almacenados en lumini
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetAllOrigen()
        {
            try
            {
                return (new OrigenManejador()).GetDataSet();
            }
            catch (Exception ex)
            {
                logManager.LogError(string.Format("{0} <br/> {1}",ex.Message,ex.StackTrace), Procesos.Alta_Persona, Modulos.WebServices_Persona);
                throw ex;
            }
        }

        /// <summary>
        /// Retorno los sexos almacenados en lumini
        /// </summary>
        /// <returns></returns>
        [WebMethod]
        public DataSet GetAllSexo()
        {
            DataSet _ds = new DataSet();

            try
            {                
                DataTable _dt = new DataTable();

                _dt.Columns.Add("id", typeof(System.Int32));
                _dt.Columns.Add("Descripcion", typeof(System.String));

                DataRow _dr = _dt.NewRow();
                _dr["id"] = int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_FEMENINO));
                _dr["Descripcion"] = "Femenino";
                _dt.Rows.Add(_dr);

                _dr = _dt.NewRow();
                _dr["id"] = int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_MASCULINO));
                _dr["Descripcion"] = "Masculino";
                _dt.Rows.Add(_dr);

                _ds.Tables.Add(_dt);
            }
            catch (Exception ex)
            {
                Exception _newEx = new Exception(string.Format("Error al mappear el sexo.\n{0}", ex.Message));
                _newEx.Source = "lumini.Web_Services_Persona_Alta_Edicion";
                logManager.LogError(_newEx.Message, Procesos.Alta_Persona, Modulos.WebServices_Persona);
                throw _newEx;
            }

            return _ds;
        }
    }
}
