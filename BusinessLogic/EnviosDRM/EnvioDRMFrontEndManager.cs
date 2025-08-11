using System;
using System.Collections.Generic;
using System.Linq;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Transactions;
using Lumini.Common;
using Lumini.BusinessLogic.Security;
using Lumini.DataAccess.PAC_Ws;
using Lumini.DataAccess.EnviosDRM;
using Lumini_PDF_Encryptation;
using System.Configuration;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class EnvioDRMFrontEndManager
    {
        private EnvioDRMFrontEndDataAccess _envioDRMDataAccess              = new EnvioDRMFrontEndDataAccess();
        private DestinatarioFrontEndDRMManager _destinatarioDRMManager      = new DestinatarioFrontEndDRMManager();

        public List<Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd> GetAllEnviosDRM(string username)
        {
            return _envioDRMDataAccess.GetAllEnviosDRM(username);
        }

        public Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd Get(int id)
        {
            Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd envio = _envioDRMDataAccess.Get(id);
            envio.Destinatarios     = _destinatarioDRMManager.GetListPersistidos(envio);

            return envio;
        }


        /// <summary>
        /// Genera PDF con marca de agua
        /// </summary>
        /// <param name="idMaterial"></param>
        public static byte[] GeneraPDFconMarcaAgua(Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd envio, Lumini.BusinessEntities.EnviosDRM.MaterialDRM material, Lumini.BusinessEntities.EnviosDRM.UsuarioDRM usuario, bool isadjunto, string _marcaIAE, string _marcaGenerica)
        {
            string _MarcaAgua = String.Empty;
            byte[] _buffer = null;
            try
            {
                if (isadjunto)
                {
                    if (envio == null)
                        _MarcaAgua = ObtenerMarcaDeAgua("Material Adjunto", "1", "01-01-1990", usuario, _marcaIAE, _marcaGenerica);
                    else
                        _MarcaAgua = ObtenerMarcaDeAgua("Material Adjunto", envio.Copias.ToString(), envio.FechaCaducidad.ToString("dd/M/yyyy"), usuario, _marcaIAE, _marcaGenerica);
                }
                else
                {
                    Lumini.BusinessEntities.Origen origen = (new OrigenManejador()).Get((new MaterialAcademicoManager()).Get(material.IdSiplac).IdOrigen);
                    if (envio == null)
                        _MarcaAgua = ObtenerMarcaDeAgua(origen.DescripcionCorta, "1", "01-01-1990", usuario, _marcaIAE, _marcaGenerica);
                    else
                        _MarcaAgua = ObtenerMarcaDeAgua(origen.DescripcionCorta, envio.Copias.ToString(), envio.FechaCaducidad.ToString("dd/M/yyyy"), usuario, _marcaIAE, _marcaGenerica);
                }

                _buffer = new byte[((byte[])material.Documento).Length];
                _buffer = ((byte[])material.Documento);
                if (_MarcaAgua != String.Empty)
                    _buffer = (new Watermark()).AddWaterMarkHeader(material.Documento, _MarcaAgua);

            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Generacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);

            }

            return _buffer;
        }


        /// <summary>
        /// Genera PDF con marca de agua
        /// </summary>
        /// <param name="idMaterial"></param>
        public static byte[] GeneraPDFconMarcaAgua(Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd envio, Lumini.BusinessEntities.EnviosDRM.MaterialDRM material, Lumini.BusinessEntities.UsuarioIAEPublishing usuario, string institucion, string paraUso, string _marcaProfesor, string _marcaParticular, string _marcaMiembro, string _marcaAustral, string _marcaInstitucion, string _marcaOrganizacion)
        {
            string _MarcaAgua = String.Empty;
            byte[] _buffer = null;
            try
            {
                _MarcaAgua = ObtenerMarcaDeAgua(usuario.IdTipoUsuario, envio, usuario, material.Copias, institucion, paraUso, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion,  _marcaOrganizacion);

                _buffer = new byte[((byte[])material.Documento).Length];
                _buffer = ((byte[])material.Documento);
                //   if (_MarcaAgua != String.Empty)
                //      _buffer = (new Watermark()).AddWaterMarkHeader(material.Documento, _MarcaAgua);

                switch (usuario.IdTipoUsuario)
                {
                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Profesor:

                        _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                        _buffer = (new Watermark()).AddWaterMarkBody(_buffer, "Do not Copy");

                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Particular:
                        if (material.Copias == 1)
                            _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                        else
                            _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Institucion:
                        if (material.Copias == 1)
                            _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                        else
                            _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Miembro:

                        _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                        _buffer = (new Watermark()).AddWaterMarkBody(_buffer, "Do not Copy");

                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Austral:
                        if (material.Copias == 1)
                            _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                        else
                            _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Antiguo:
                       if (material.Copias == 1)
                            _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                        else
                            _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.OrganizacionNoAcademica:
                        if (material.Copias == 1)
                            _buffer = (new Watermark()).AddWaterMarkBody(material.Documento, "Do not Copy");
                        else
                            _buffer = (new Watermark()).AddWaterMarkLeft(material.Documento, _MarcaAgua);
                        break;

                    default:

                        break;
                }

            }
            catch (Exception ex)
            {
                Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Generacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);

            }

            return _buffer;
        }

        private static string ObtenerMarcaDeAgua(int tipoUsuario, Lumini.BusinessEntities.EnviosDRM.EnvioDRMFrontEnd envio, Lumini.BusinessEntities.UsuarioIAEPublishing usuario, int copias, string institucion, string paraUso, string _marcaProfesor, string _marcaParticular, string _marcaMiembro, string _marcaAustral, string _marcaInstitucion, string _marcaOrganizacion)
        {
            try
            {
                string _MarcaAgua = "Do not Copy";

                switch (tipoUsuario)
                {
                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Profesor:

                        _MarcaAgua = _marcaProfesor.Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));

                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Particular:

                        _MarcaAgua = _marcaParticular.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|ParaUso|", paraUso).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Institucion:

                        _MarcaAgua = _marcaInstitucion.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|Institucion|", institucion).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Miembro:

                        _MarcaAgua = _marcaMiembro.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|ParaUso|", paraUso).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Austral:

                        _MarcaAgua = _marcaAustral.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|Institucion|", institucion).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.Antiguo:

                        _MarcaAgua = _marcaParticular.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|ParaUso|", paraUso).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    case (int)UsuarioIAEPublishingManager.TipoUsuario.OrganizacionNoAcademica:

                        _MarcaAgua = _marcaOrganizacion.Replace("|FechaCompra|", envio.FechaCreacion.Value.ToString("dd/M/yyyy")).Replace("|Institucion|", institucion).Replace("|Copias|", copias.ToString()).Replace("|Nombre|", usuario.UsuarioNombre).Replace("|Apellido|", usuario.UsuarioApellido).Replace("|FechaCaducidad|", envio.FechaCaducidad.ToString("dd/M/yyyy"));


                        break;

                    default:

                        _MarcaAgua = String.Empty;

                        break;
                }

                return _MarcaAgua;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener marca de agua del material academico. Error: " + ex.Message, ex);
            }
        }


        private static string ObtenerMarcaDeAgua(string origen, string copias, string fechaCaducidad, Lumini.BusinessEntities.EnviosDRM.UsuarioDRM usuario, string _marcaIAE, string _marcaGenerica)
        {
            try
            {
                string _MarcaAgua = "Do not Copy";



                //4: Nota Tecnica
                //3: Caso
                switch (origen)
                {
                    case "IAE":

                        _MarcaAgua = _marcaIAE.Replace("|Copias|", copias).Replace("|Nombre|", usuario.Nombre).Replace("|Apellido|", usuario.Apellido).Replace("|FechaCaducidad|", fechaCaducidad);


                        break;

                    case "IESE":

                        _MarcaAgua = _marcaGenerica.Replace("|Copias|", copias).Replace("|Nombre|", usuario.Nombre).Replace("|Apellido|", usuario.Apellido).Replace("|FechaCaducidad|", fechaCaducidad);


                        break;
                    case "HA":

                        _MarcaAgua = String.Empty;

                        break;

                    default:

                        _MarcaAgua = _marcaGenerica.Replace("|Copias|", copias).Replace("|Nombre|", usuario.Nombre).Replace("|Apellido|", usuario.Apellido).Replace("|FechaCaducidad|", fechaCaducidad);

                        break;
                }

                return _MarcaAgua;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener marca de agua del material academico. Error: " + ex.Message, ex);
            }
        }






     
    }
}
