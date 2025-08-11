using System;
using System.Data;
using System.Collections.Generic;
using System.IO;
using Lumini.BusinessEntities;
using Lumini.DataAccess;
using Lumini_PDF_Encryptation;
using System.Diagnostics;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;
using System.Configuration;


namespace Lumini.BusinessLogic
{
    public class DrmManager
    {
        /// <summary>
        /// Retorna o establece si se debe bloquear el proceso de generarOPN
        /// </summary>
        public bool lockProcess { get; set; }

        /// <summary>
        /// Retorna o establece si se debe bloquear el proceso envío de Material Digital
        /// </summary>
        public bool lockMaterialDigital { get; set; }

        /// <summary>
        /// Retorna la entidad DRM Requerida
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        public DRM Get(object idDRM)
        {
            return (new DrmDataAccess()).Get((new Guid(idDRM.ToString())));
        }

        /// <summary>
        /// Retorna la lista de DRM
        /// </summary>
        /// <returns></returns>
        public List<DRM> GetList()
        {
            return (new DrmDataAccess()).GetList();
        }

        public void GenerarDesdeDecidir(int idOperacion)
        {
            try
            {
                PedidoIAEPublishing _pedido = (new PedidoIAEPublishingManager()).Get(idOperacion);

                if (_pedido == null)
                    return;
                                
                List<PedidoIAEPDetalle> _pd = (new PedidoIAEPDetalleManager()).GetByPedido(_pedido.Id);
                UsuarioIAEPublishing _usuario = (new UsuarioIAEPublishingManager()).Get(_pedido.IdUsuarioIAEP);
                string _pass = GenerarPassword((new UsuarioIAEPublishingManager()).Get(_pedido.IdUsuarioIAEP).UsuarioLogin);

                foreach (PedidoIAEPDetalle _pedidoDetalle in _pd)
                {
                    DRM _entity = new DRM();

                    _entity.CantidadAperturasPermitidas = 100; //Falta definir en pedido
                    _entity.CantidadCopiasPermitidas = _pedidoDetalle.CantidadImpresiones;
                    _entity.Estado = Enumeraciones.EnumEstadoPedido.Enviado_pagado.ToString();
                    _entity.FechaLimite = _pedidoDetalle.FechaVencimiento.AddDays(double.Parse(System.Configuration.ConfigurationSettings.AppSettings["DIAS_CADUCIDAD"]));
                    _entity.idMaterialAcademico = _pedidoDetalle.IdMaterialAcademico;
                    _entity.idPedidoDetallePublishing = _pedidoDetalle.Id;
                    _entity.idUsuarioPublishing = _pedido.IdUsuarioIAEP;
                    _entity.PermitirGrabar = false; //Falta definir en pedido
                    _entity.UsuarioLogin = _usuario.UsuarioLogin;
                    _entity.UsuarioPassword = Common.Encryptation.Encrypt(_usuario.UsuarioPassword);
                    _entity.idUsuarioCGPD = 0;
                    _entity.IP_ultimoAcceso = string.Empty;
                    _entity.DrmPassword = _pass; 

                    Insert(_entity);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Crea o actualiza los arhivos Foc
        /// </summary>
        /// <param name="idMaterial"></param>
        public void GenerarOPN()
        {
            DataTable _dt = (new NotificacionesManager()).GetNotificacionesUpdateOPN();
            foreach (DataRow row in _dt.Rows)
            {
                lockProcess = true;

                if (System.Diagnostics.Process.GetProcessesByName("FOcmd") != null && System.Diagnostics.Process.GetProcessesByName("FOcmd").Length > 0)
                {
                    break;
                }

                Guid _idDrm = new Guid(row[0].ToString());
                //armo el path
                string _pathConverter = System.Configuration.ConfigurationSettings.AppSettings["CONVERTER_PATH"];
                string _pathPDFTemp = string.Format("{0}\\{1}.pdf", System.Configuration.ConfigurationSettings.AppSettings["PDF_TEMP_PATH"], Guid.NewGuid().ToString());
                string _pathOPN = string.Format("{0}\\{1}.opn", System.Configuration.ConfigurationSettings.AppSettings["OPN_PATH"], _idDrm.ToString());
                string _pathFoc = string.Format("{0}", System.Configuration.ConfigurationSettings.AppSettings["FOC_CONFIG_PATH"]);
                bool _opnError = false;
                try
                {
                    //Si existe el archivo opn lo elimino
                    if (File.Exists(_pathOPN))
                        File.Delete(_pathOPN);

                    //Valido si el usuario es excentoDoNotCopy
                    bool _addWaterMark = !(new UsuarioIAEPublishingManager()).isUsuarioExcentoDoNotCopyByDRM(_idDrm);
                    //Obtengo el objeto DRM
                    DRM _oDRM = Get(_idDrm);

                    //obtengo el documentoPDF
                    object _pdfDocument;

                    if (_oDRM.idMaterialAcademico > 0)
                        _pdfDocument = (new MaterialAcademicoManager()).Get(_oDRM.idMaterialAcademico).DocumentoPDF;
                    else
                        _pdfDocument = (new DrmManualManager()).Get(_oDRM.IdDrmManual.Value).Documento;

                    byte[] _buffer = null;

                    //agrego la marca de agua al material
                    if (_addWaterMark)
                    {
                        _buffer = (new Watermark()).AddWaterMarkOPN(_pdfDocument);
                    }
                    else
                    {
                        _buffer = new byte[((byte[])_pdfDocument).Length];
                        _buffer = ((byte[])_pdfDocument);
                    }

                    //Genero el pdf Temporal                    
                    FileStream _temp = new FileStream(_pathPDFTemp, FileMode.Create, FileAccess.ReadWrite);
                    _temp.Write(_buffer, 0, _buffer.Length);
                    _temp.Close();

                    System.Threading.Thread.Sleep(int.Parse(System.Configuration.ConfigurationSettings.AppSettings["CREAR_PDF_SLEEP"]));


                    //Genero el nuevo archivo OPN
                    string _exe = string.Format("{0} -f {1} -p {2} -i {3} -k f8385a1a065cdb55bf2348d612999011 -d {4}", _pathConverter, _pathPDFTemp, _pathOPN, _idDrm.ToString(), _pathFoc);

                    System.Diagnostics.ProcessStartInfo info = new System.Diagnostics.ProcessStartInfo("CMD.EXE", "/C " + _exe);

                    info.WindowStyle = ProcessWindowStyle.Hidden;
                    System.Diagnostics.Process.Start(info);
                    int serviceInterval = int.Parse(System.Configuration.ConfigurationSettings.AppSettings["INTERVAL"]) * 1000 * 60;

                    int acumulativeSleep = 0;
                    while (!File.Exists(_pathOPN) && !_opnError)
                    {
                        acumulativeSleep += 5000;
                        System.Threading.Thread.Sleep(5000);
                        if (acumulativeSleep >= (serviceInterval - int.Parse(System.Configuration.ConfigurationSettings.AppSettings["OPN_DIFERENCE_SLEEP"])))
                            _opnError = true;
                    }

                    if (_opnError)
                    {
                        Log.logManager.LogError(string.Format("Error al generar el OPN para el DRMID:{0}", _idDrm.ToString()), Lumini.BusinessLogic.Enumeraciones.Procesos.Generacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);
                        int reintentos = 0;
                        while (System.Diagnostics.Process.GetProcessesByName("FOcmd") != null && System.Diagnostics.Process.GetProcessesByName("FOcmd").Length > 0 && reintentos < 5)
                        {
                            if(!System.Diagnostics.Process.GetProcessesByName("FOcmd")[0].HasExited)
                                System.Diagnostics.Process.GetProcessesByName("FOcmd")[0].Kill();
                            reintentos++;
                            System.Threading.Thread.Sleep(5000);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message, ex.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Generacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);
                }
                finally
                {
                    try
                    {
                        (new NotificacionesManager()).ActualizarEstadoOPN(_idDrm);
                    }
                    catch
                    {
                        Log.logManager.LogError(string.Format("{0} <br/> {1}", "Error en el sql", "timeout del sql" + _pathPDFTemp), Lumini.BusinessLogic.Enumeraciones.Procesos.Generacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);
                    }
                    //Actualizo la tabla notificaciones para que no regenere el opn
                    

                    //Elimino el pdf
                    if (File.Exists(_pathPDFTemp))
                    {
                        int reintentosPdf = 0;
                        while (File.Exists(_pathPDFTemp) && reintentosPdf <= 10)
                        {
                            try
                            {
                                File.Delete(_pathPDFTemp);
                            }
                            catch(Exception ex)
                            {
                                //no se pudo borrar el PDF
                            }
                            reintentosPdf++;
                            System.Threading.Thread.Sleep(5000);
                        }
                        if (File.Exists(_pathPDFTemp))
                        {
                            // como no se pudo eliminar el archivo PDF, logueo el error
                            Log.logManager.LogError(string.Format("{0} <br/> {1}", "Error al Eliminar PDF temporal", "No se pudo eliminar el PDF temporal en el PATH: " + _pathPDFTemp), Lumini.BusinessLogic.Enumeraciones.Procesos.Generacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);
                        }
                    }
                }
                if (_opnError)
                    break;
            }
            lockProcess = false;
        }


        /// <summary>
        /// Elimina los archivos despues de vencidos
        /// </summary>
        /// <param name="idMaterial"></param>

        public  void DeleteOpn()
        {

            DataTable _dt = (new NotificacionesDataAccess()).GetOPNtoDElete().Tables[0];
            foreach (DataRow row in _dt.Rows)
            {


                Guid _idDrm = new Guid(row[0].ToString());
                //armo el path
                           
                string _pathOPN = string.Format("{0}\\{1}.opn", System.Configuration.ConfigurationSettings.AppSettings["OPN_PATH"], _idDrm.ToString());
                
                
                try
                {
                    //Si existe el archivo opn lo elimino
                    if (File.Exists(_pathOPN))
                        File.Delete(_pathOPN);
                }
                catch (Exception e) 
                {
                    Log.logManager.LogError(string.Format("{0} <br/> {1}", e.Message, e.StackTrace), Lumini.BusinessLogic.Enumeraciones.Procesos.Eliminacion_OPN, Lumini.BusinessLogic.Enumeraciones.Modulos.Notificaciones);
                }

            }
        }

        /// <summary>
        /// Persiste el objeto DRM
        /// </summary>
        /// <param name="objec"></param>
        public void Insert(DRM objec)
        {
            (new DrmDataAccess()).Insert(objec);

            //Agrego la notificación
            Notificaciones _nEntity = new Notificaciones();
            _nEntity.Id_DRM = objec.idDRM;
            _nEntity.FechaAlta = DateTime.Now;
            _nEntity.Enviado = false;
            _nEntity.Email_Recupero_Password = string.Empty;
            _nEntity.ActualizarOPN = true;

            (new NotificacionesDataAccess()).Insert(_nEntity);

        }

        /// <summary>
        /// /Actualiza el objeto DRM
        /// </summary>
        /// <param name="objec"></param>
        public void Update(DRM objec)
        {
            (new DrmDataAccess()).Update(objec);
        }

        /// <summary>
        /// Generar la password partiendo del valor
        /// </summary>
        /// <param name="valor"></param>
        /// <returns></returns>
        public string GenerarPassword(string valor)
        {
            string _allowedChars = "abcdefghijkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            Byte[] randomBytes = new Byte[10];
            char[] chars = new char[10];
            int allowedCharCount = _allowedChars.Length;

            for (int i = 0; i < 10; i++)
            {
                Random randomObj = new Random();
                randomObj.NextBytes(randomBytes);
                chars[i] = _allowedChars[(int)randomBytes[i] % allowedCharCount];
            }

            string _result = new string(chars);
            return (_result.Length > 10) ? _result.Substring(0, 9) : _result;
        }

        #region Constructor

        public DrmManager()
        {
            this.lockProcess = false;
        }

        #endregion Constructor



      

    }
}
