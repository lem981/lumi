using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;

namespace Lumini_PDF_Validator
{
    public class Validation
    {
        DRM _dRM = new DRM();
        bool _isFileOpen = false;

        public string validate(object idDRM, object user, object password, object copies, object servId, object docuId, object code, bool isFileOpen)
        {               
            try
            {
                _dRM = (new DrmManager()).Get(idDRM);
                _isFileOpen = isFileOpen;
                if (_dRM == null)
                    return string.Empty;

                string _retVal = result(open(user, password, idDRM,copies), print(copies, idDRM), save(idDRM), servId, docuId, code);

                _dRM.FechaUltimoAcceso = DateTime.Now;
                (new DrmManager()).Update(_dRM);

                return _retVal;
            }
            catch(Exception e)
            {
                throw;
            }
        }

        enum PermisosDocument
        {
            Denegar = 0,
            Open = 1,
            Print = 4,
            save = 64
        }

        enum ExcepcionMessage
        { 
            APERTURAS_SUPERADAS,
            COPIAS_SUPERADAS,
            LOGIN_ERROR,
            FECHA_EXPIRADA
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
        string result(int open, int print, int save, object servId, object docuId, object code)
        {               
            int _perm = (open + print + save);

            return string.Format("RetVal=1&ServId={0}&DocuId={1}&Perms={2}&Code={3}&UserTimeOut=10", servId.ToString(), docuId.ToString(), _perm.ToString(), code.ToString());
        }

        /// <summary>
        /// valida si el usuario tiene permiso para ecceder al documento
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        int open(object user, object password, object idDRM, object copies)
        {
            if ((!_dRM.UsuarioLogin.Equals(user.ToString()) || !_dRM.DrmPassword.Equals(password.ToString()))&& (int) copies == 0)
                throw DrmException(ExcepcionMessage.LOGIN_ERROR);  

            if (_dRM.CantidadAperturasRealizadas >= _dRM.CantidadAperturasPermitidas)
                throw DrmException(ExcepcionMessage.APERTURAS_SUPERADAS);

            if (DateTime.Now.Date > _dRM.FechaLimite.Date)
                throw DrmException(ExcepcionMessage.FECHA_EXPIRADA);

            if (((int)copies) == 0)
                _dRM.CantidadAperturasRealizadas = (_dRM.CantidadAperturasRealizadas + 1);
            
            return ((int)PermisosDocument.Open);            
        }

        /// <summary>
        /// Valida si el usuario puede realizar impresiones
        /// </summary>
        /// <param name="copies"></param>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        int print(object copies, object idDRM)
        {
            int _copias = (_dRM.CantidadCopiasRealizadas + (int)copies);;

            if ((int)copies > 0)
            {
                if (_copias > _dRM.CantidadCopiasPermitidas)
                    throw DrmException(ExcepcionMessage.COPIAS_SUPERADAS);   
             
                _dRM.CantidadCopiasRealizadas = _copias;
            }

            return ((int)PermisosDocument.Print);
        }

        /// <summary>
        /// Valida si el usuario puede guardar una copia del documento
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        int save(object idDRM)
        {
            if (_dRM.PermitirGrabar)
                return ((int)PermisosDocument.save);

            return ((int)PermisosDocument.Denegar);
        }

        /// <summary>
        /// Administra las expectiones
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        Exception DrmException(ExcepcionMessage message)
        {
            string _error = string.Empty;

            if (!_isFileOpen || message.Equals(ExcepcionMessage.LOGIN_ERROR))
                _error = "RetVal=0&Reason=BadUserPwd"; //string.Format("RetVal=0&Error={0}", ConfigurationSettings.AppSettings[message.ToString()]);
            else
                _error = string.Format("RetVal=0&Error={0}", ConfigurationSettings.AppSettings[message.ToString()]);

            Exception _ex = new Exception(_error);
            _ex.Source = "DRM";

            return _ex;
        }  
    }
}
