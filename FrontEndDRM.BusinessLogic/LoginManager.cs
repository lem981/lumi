using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using FrontEndDRM.BusinessLogic.MaterialDRM_WS;

namespace FrontEndDRM.BusinessLogic
{
    public class LoginManager
    {
        private MaterialDRMSoapClient _service = new MaterialDRMSoapClient();

        public bool Login(string AdNickName, string Password)
        {
            try
            {
                return _service.Login(AdNickName, Password);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool Login(string AdNickName)
        {
            try
            {
                return _service.LoginWithUserName(AdNickName);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool SendMailRecoveryPassword(string email)
        {
            try
            {
                return _service.SendMailRecoveryPassword(email);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}