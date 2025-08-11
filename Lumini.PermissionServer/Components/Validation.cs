using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.BusinessEntities.Envios;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Envios;
using Lumini.DataAccess;
using Lumini.Common;

namespace Lumini.PermissionServer
{
    public class Validation
    {
        public string validate(PermisoManager _permisoManager, Permiso permiso, Material material, Destinatario destinatario, Envio envio, int copies, string servId, string docuId, string code, string stamp, bool usuarioGenerico, string OfflineFail, string OfflinePrints, string OfflineOpens, string OfflineExpire)
        {
            try
            {
                string _retVal = result(open(_permisoManager, permiso, material, copies, OfflineOpens, OfflinePrints), print(_permisoManager, permiso, material, copies, OfflineFail), save(permiso, material), servId, docuId, code, stamp, permiso, material, destinatario, envio, usuarioGenerico, OfflineFail, OfflinePrints, OfflineOpens, OfflineExpire);
                return _retVal;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        enum PermisosDocument
        {
            Denegar = 0,
            Open = 1,
            Print = 4,
            save = 96
        }

        enum ExcepcionMessage
        {
            APERTURAS_SUPERADAS,
            COPIAS_SUPERADAS,
            LOGIN_ERROR,
            FECHA_SUPERADA
        }

        /// <summary>
        /// Retorna el resultado de las validaciones
        /// </summary>
        /// <param name="open"></param>
        /// <param name="print"></param>
        /// <param name="save"></param>
        /// <param name="servId"></param>
        /// <param name="docuId"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        string result(int open, int print, int save, string servId, string docuId, string code, string stamp, Permiso permiso, Material material, Destinatario destinatario, Envio envio, bool usuarioGenerico, string OfflineFail, string OfflinePrints, string OfflineOpens, string OfflineExpire)
        {
            int _perm = (open + print + save);
            if (permiso.MarcaDeAgua)
            {
                if(usuarioGenerico)
                    return string.Format("RetVal=2&ServId={0}&Stamp={1}&DocuId={2}&Perms={3}&Code={4}&BlockScreenshot=true&NotifyPages=false&OfflinePrints=" + ((permiso.ImpresionesSinLimite) ? "unlimited" : permiso.Impresiones.ToString()) + "&OfflineExpire=" + permiso.FechaCaducidad.Value.ToString("yyyy/MM/dd") + " 18:30:00" + "&OfflineOpens=" + ((permiso.AperturasSinLimite) ? "unlimited" : (permiso.Aperturas + 1).ToString()) + "&markwater=type=view,template=header,align=center,fontname=Helvetica,fontsize=8,fillcolor=0.501961-0.501961-0.501961,text=Esta copia es de uso exclusivo para los participantes del programa {5}. IAE Business School. Todos los derechos se encuentran reservados.", servId, stamp, docuId, _perm.ToString(), code, envio.Programa);
                else
                    return string.Format("RetVal=2&ServId={0}&Stamp={1}&DocuId={2}&Perms={3}&Code={4}&BlockScreenshot=true&NotifyPages=false&OfflinePrints=" + ((permiso.ImpresionesSinLimite) ? "unlimited" : permiso.Impresiones.ToString()) + "&OfflineExpire=" + permiso.FechaCaducidad.Value.ToString("yyyy/MM/dd") + " 18:30:00" + "&OfflineOpens=" + ((permiso.AperturasSinLimite) ? "unlimited" : (permiso.Aperturas + 1).ToString()) + "&markwater=type=view,template=header,align=center,fontname=Helvetica,fontsize=8,fillcolor=0.501961-0.501961-0.501961,text=Esta copia es de uso exclusivo para {5}. IAE Business School. Todos los derechos se encuentran reservados.", servId, stamp, docuId, _perm.ToString(), code, destinatario.Nombre + " " + destinatario.Apellido);
            }
            else
                return string.Format("RetVal=2&ServId={0}&Stamp={1}&DocuId={2}&Perms={3}&Code={4}&BlockScreenshot=true&NotifyPages=false&OfflinePrints=" + ((permiso.ImpresionesSinLimite) ? "unlimited" : permiso.Impresiones.ToString()) + "&OfflineExpire=" + permiso.FechaCaducidad.Value.ToString("yyyy/MM/dd") + " 18:30:00" + "&OfflineOpens=" + ((permiso.AperturasSinLimite) ? "unlimited" : (permiso.Aperturas + 1).ToString()) + "", servId, stamp, docuId, _perm.ToString(), code);
        }

        /// <summary>
        /// valida si el usuario tiene permiso para ecceder al documento
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        int open(PermisoManager _permisoManager, Permiso permiso, Material material, int copies, string OfflineOpens, string OfflinePrints)
        {
            if (OfflinePrints != string.Empty && OfflinePrints != "")
            {
                permiso.Impresiones = System.Convert.ToInt32(OfflinePrints);
                _permisoManager.InsertOrUpdate(permiso);
            }

            if (permiso.FechaCaducidad != null && permiso.FechaCaducidad.Value != null)
            {
                if(permiso.FechaCaducidad.Value.Date < DateTime.Now.Date)
                    throw PermissionServerException(ExcepcionMessage.FECHA_SUPERADA);
            }

            if (!permiso.AperturasSinLimite && ((int)copies) == 0)
            {
                if(permiso.Aperturas == 0)
                    throw PermissionServerException(ExcepcionMessage.APERTURAS_SUPERADAS);

                //Este es el primer request al servidor, antes de asignar los permisos offline, la primera vez que abre el archivo
                if (OfflineOpens.Equals(string.Empty) && permiso.Aperturas > 0)
                    permiso.Aperturas = (permiso.Aperturas - 1);
                else
                {
                    // Este request viene de un archivo con permisos offline, donde caducó alguna variable.
                    permiso.Aperturas = System.Convert.ToInt32(OfflineOpens);
                    _permisoManager.InsertOrUpdate(permiso);
                    throw PermissionServerException(ExcepcionMessage.APERTURAS_SUPERADAS);
                }
            }
            return ((int)PermisosDocument.Open);
        }

        /// <summary>
        /// Valida si el usuario puede realizar impresiones
        /// </summary>
        /// <param name="impresionesSolicitadas"></param>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        int print(PermisoManager _permisoManager, Permiso permiso, Material material, int impresionesSolicitadas, string OfflineFail)
        {
            if (!permiso.ImpresionesSinLimite)
            {
                int impresionesPermitidas = permiso.Impresiones;
                if (impresionesSolicitadas > 0 && OfflineFail.Equals("4"))
                    impresionesPermitidas = 0;

                if (impresionesPermitidas == 0 && impresionesSolicitadas > 0)
                {
                    if (permiso.Impresiones > 0)
                    {
                        permiso.Impresiones = impresionesPermitidas;
                        _permisoManager.InsertOrUpdate(permiso);
                    }
                    throw PermissionServerException(ExcepcionMessage.COPIAS_SUPERADAS);
                }
            }
            return ((int)PermisosDocument.Print);
        }

        /// <summary>
        /// Valida si el usuario puede guardar una copia del documento
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        int save(Permiso permiso, Material material)
        {
            if (!permiso.CopiaLocal)
                return ((int)PermisosDocument.Denegar);
            else
                return ((int)PermisosDocument.save);
        }

        /// <summary>
        /// Administra las expectiones
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        Exception PermissionServerException(ExcepcionMessage message)
        {
            string _error = string.Empty;

            if (message.Equals(ExcepcionMessage.LOGIN_ERROR))
                _error = "RetVal=0&Reason=BadUserPwd"; //string.Format("RetVal=0&Error={0}", ConfigurationSettings.AppSettings[message.ToString()]);
            else
                _error = string.Format("RetVal=0&Error={0}", ConfigurationManager.AppSettings[message.ToString()]);

            Exception _ex = new Exception(_error);
            _ex.Source = "DRM";

            return _ex;
        }
    }
}
