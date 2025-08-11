using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;

namespace Lumini.WebServices.Logic
{
    public class PersonaLogic 
    {

        public static void Mapping(Persona nPersona, string nombre, string segundoNombre, string apellido,
                                    string usuarioNT, int idtipoDocumento, string documento, bool isAcademico,
                                    int idSexo, string Pais, string procedencia)
        {
            try
            {
                int _idPais=0;
                //Obtengo el id del pais
                var _pais = from p in (new PaisManejador()).GetList()
                            where p.Descripcion.ToUpper() == Pais.ToUpper()
                            select p;

                if (_pais.Count() > 0)
                    _idPais = _pais.ElementAt(0).Id;

                //Valido los id entre los diferentes sistemas
                validarTipoDocumento(idtipoDocumento);
                validarSexo(idSexo);
                validarPais(_idPais);

                //Mappeo la persona
                nPersona.PrimerNombre = nombre;
                nPersona.SegundoNombre = segundoNombre;
                nPersona.Apellidos = apellido;
                nPersona.UsuarioNT = usuarioNT;
                nPersona.idTipoDocumento = idtipoDocumento;
                nPersona.CUIL = GenerarCuil(documento, idSexo, _idPais);
                nPersona.Procedencia = procedencia;
                nPersona.Sexo = idSexo;
                nPersona.IdPais = _idPais;
                nPersona.SincronismoOk = true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Valido que exista el tipo de documento
        /// </summary>
        /// <param name="idTDoc"></param>
        static void validarTipoDocumento(int idTDoc)
        {
            if ((new TipoDocumentoManager()).Get(idTDoc) == null)
            {
                Exception _newEx = new Exception(string.Format("No se encontro en Lumini el tipo de documento con id ({0}).", idTDoc.ToString()));
                _newEx.Source = "Lumini.Web_Services.Personas";                
                throw _newEx;
            }
        }

        /// <summary>
        /// Valido que exista el id en lumini
        /// </summary>
        /// <param name="idSexo"></param>
        static void validarSexo(int idSexo) 
        {
            string idMasculino = WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_MASCULINO);
            string idFemenino = WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_FEMENINO);

            if (idSexo == 0)
                return;

            if (!idFemenino.Equals(idSexo.ToString()) && !idMasculino.Equals(idSexo.ToString()))
            {
                Exception _newEx = new Exception(string.Format("No se encontro en Lumini el sexo con id ({0}).", idSexo.ToString()));
                _newEx.Source = "Lumini.Web_Services.Personas";
                throw _newEx;
            }
        }

        /// <summary>
        /// Valido que exista el pais en lumini
        /// </summary>
        /// <param name="idPais"></param>
        static void validarPais(int idPais)
        {   
            if ((new PaisManejador()).Get(idPais) == null)
            {
                Exception _newEx = new Exception(string.Format("No se encontro en Lumini el pais con id ({0}).", idPais.ToString()));
                _newEx.Source = "Lumini.Web_Services.Personas";
                throw _newEx;                
            }
        }

        /// <summary>
        /// Genero el número de cuil
        /// </summary>
        /// <param name="documento"></param>
        /// <param name="idSexo"></param>
        /// <param name="idPais"></param>
        /// <returns></returns>
        static string GenerarCuil(object documento,object idSexo,object idPais )
        {
            try
            {
                return (new PersonaManager()).CrearNumeroCUIL(documento, idSexo, idPais);
            }
            catch (Exception e)
            {
                Exception _newEx = new Exception("Error al generar el número de CUIL.");
                _newEx.Source = "Lumini.Web_Services.Personas";
                throw _newEx;
            }
        }        
                
    }
}
