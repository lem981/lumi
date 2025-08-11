using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Script.Services;
using System.Web.Script.Serialization;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessLogic;
using System.Web.Services.Protocols;
using System.Xml.Serialization;
using System.Xml;
using System.Data;
using Lumini.BusinessEntities;


namespace Lumini.WebServices
{
    /// <summary>
    /// Descripción breve de Publishing
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio Web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class Publishing : System.Web.Services.WebService
    {

        [WebMethod]
        public void UsuarioIAEPublishingManager_PublishingLoggin(string user, string password)
        {
            try
            {
                new UsuarioIAEPublishingManager().PublishingLoggin(user, password);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public DataSet MaterialAcademicoManager_GetBuscarSharePoint(int idMencionAutor, string buscar, int actividad, int contratoCesion, int resguardoTitulo, int resguardoObra, int idAreaAcademica, int idTipoMaterial, int idOrigen, int idIdioma, int idIndustria, int idPersonaAutor, bool buscarSoloTitulo, bool DescripcionesEnIngles, bool solo_Teaching_Note)
        {
            try
            {
                return new MaterialAcademicoManager().GetBuscarSharePoint(idMencionAutor,buscar,actividad,contratoCesion,resguardoTitulo,resguardoObra,idAreaAcademica,idTipoMaterial,idOrigen,idIdioma,idIndustria,idPersonaAutor,buscarSoloTitulo,DescripcionesEnIngles,solo_Teaching_Note);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public UsuarioIAEPublishing UsuarioIAEPublishingManager_GetByUsuarioLoggin(string usuarioLoggin)
        {
            try
            {
                return (new UsuarioIAEPublishingManager()).GetByUsuarioLoggin(usuarioLoggin);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public UsuarioIAEPublishing UsuarioIAEPublishingManager_GetAntiguoByNroDocumento(string nroDocumento, int idTipoDocumento)
        {
            try
            {
                return (new UsuarioIAEPublishingManager()).GetAntiguoByNroDocumento(nroDocumento, idTipoDocumento);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void UsuarioIAEPublishingManager_Insert(UsuarioIAEPublishing usuarioIAEPublishing)
        {
            try
            {
                (new UsuarioIAEPublishingManager()).Insert(usuarioIAEPublishing);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void UsuarioIAEPublishingManager_Update(UsuarioIAEPublishing usuarioIAEPublishing)
        {
            try
            {
                (new UsuarioIAEPublishingManager()).Update(usuarioIAEPublishing);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void UsuarioIAEPublishingManager_RecuperarPassword(string mailto)
        {
            try
            {
                (new UsuarioIAEPublishingManager()).RecuperarPassword(mailto);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void UsuarioIAEPublishingManager_PasswordUpdate(UsuarioIAEPublishing usuario, string nuevaPassword)
        {
            try
            {
                (new UsuarioIAEPublishingManager()).PasswordUpdate(usuario, nuevaPassword);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public DataSet MaterialAcademicoManager_GetMaterialAcademicoSharePoint(int idMaterial, bool isIngles, int idUsuarioIAEPublishing)
        {
            try
            {
                return new MaterialAcademicoManager().GetMaterialAcademicoSharePoint(idMaterial, isIngles, idUsuarioIAEPublishing);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }


        [WebMethod]
        public DataSet MaterialAcademicoManager_GetMaterialesRelacionadosSharePoint(bool isIngles, int idMaterialPadre)
        {
            try
            {
                return new MaterialAcademicoManager().GetMaterialesRelacionadosSharePoint(isIngles, idMaterialPadre);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public DataTable MaterialAcademicoManager_GetMaterialesNovedadSharePoint(int idMencionAutor, string buscar, int actividad, int contratoCesion, int resguardoTitulo, int resguardoObra, int idAreaAcademica, int idTipoMaterial, int idOrigen, int idIdioma, int idIndustria, int idPersonaAutor, bool buscarSoloTitulo, bool DescripcionesEnIngles, bool solo_Teaching_Note)
        {
            try
            {
                return new MaterialAcademicoManager().GetMaterialesNovedadSharePoint(idMencionAutor, buscar, actividad, contratoCesion, resguardoTitulo, resguardoObra, idAreaAcademica, idTipoMaterial, idOrigen, idIdioma, idIndustria, idPersonaAutor, buscarSoloTitulo, DescripcionesEnIngles,solo_Teaching_Note);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public DataTable MaterialAcademicoManager_GetMaterialesDestacadoSharePoint(int idMencionAutor, string buscar, int actividad, int contratoCesion, int resguardoTitulo, int resguardoObra, int idAreaAcademica, int idTipoMaterial, int idOrigen, int idIdioma, int idIndustria, int idPersonaAutor, bool buscarSoloTitulo, bool DescripcionesEnIngles, bool solo_Teaching_Note)
        {
            try
            {
                return new MaterialAcademicoManager().GetMaterialesDestacadoSharePoint(idMencionAutor, buscar, actividad, contratoCesion, resguardoTitulo, resguardoObra, idAreaAcademica, idTipoMaterial, idOrigen, idIdioma, idIndustria, idPersonaAutor, buscarSoloTitulo, DescripcionesEnIngles, solo_Teaching_Note);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void PedidoIAEPDetalleManager_Delete(int id)
        {
            try
            {
                (new PedidoIAEPDetalleManager()).Delete(id);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public PedidoIAEPublishing PedidoIAEPublishingManager_GetNewPedidoSharePoint(int idUsuarioIAEP)
        {
            try
            {
                return (new PedidoIAEPublishingManager()).GetNewPedidoSharePoint(idUsuarioIAEP);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public PedidoIAEPublishing PedidoIAEPublishingManager_PersistirPedidoAnonimo(PedidoIAEPublishing pedidoIAE, int idUsuarioPublishing)
        {
            try
            {
                return (new PedidoIAEPublishingManager()).PersistirPedidoAnonimo(pedidoIAE, idUsuarioPublishing);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public PedidoIAEPublishing PedidoIAEPublishingManager_Get(int id, int idUsuarioPublisging)
        {
            try
            {
                return (new PedidoIAEPublishingManager()).Get(id, idUsuarioPublisging);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void PedidoIAEPublishingManager_AddDetalleUsuarioAnonimo(PedidoIAEPublishing pedidoIAEP, int idMaterialAcademico, int cantidadImpresiones, decimal precioUSD, decimal precioPesos)
        {
            try
            {
                (new PedidoIAEPublishingManager()).AddDetalleUsuarioAnonimo(pedidoIAEP, idMaterialAcademico, cantidadImpresiones, precioUSD, precioPesos);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void PedidoIAEPublishingManager_AddPedidoDetalle(PedidoIAEPublishing pedidoIAE, int idMaterialAcademico, int cantidadImpresiones, decimal precioUSD, decimal precioPesos)
        {
            try
            {
                (new PedidoIAEPublishingManager()).AddPedidoDetalle(pedidoIAE, idMaterialAcademico, cantidadImpresiones, precioUSD, precioPesos);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public void PedidoIAEPublishingManager_GenerarPedidoTeachingNote(int idUsuarioIAE, int idMaterialAcademico)
        {
            try
            {
                (new PedidoIAEPublishingManager()).GenerarPedidoTeachingNote(idUsuarioIAE, idMaterialAcademico);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public List<TipoDocumento> TipoDocumentoManager_GetList()
        {
            try
            {
                return (new TipoDocumentoManager()).GetList();
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public List<TipoUsuario> TipoUsuarioManager_GetList()
        {
            try
            {
                return (new TipoUsuarioManager()).GetList();
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }

        [WebMethod]
        public TipoUsuario TipoUsuarioManager_Get(int id)
        {
            try
            {
                return (new TipoUsuarioManager()).Get(id);
            }
            catch (Exception ex)
            {
                throw new SoapException(ex.Message, SoapException.ServerFaultCode, "Lumini", ex);
            }
        }
    }
}