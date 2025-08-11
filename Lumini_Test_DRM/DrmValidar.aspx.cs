using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Lumini_PDF_Validator;
using Lumini_Test_DRM.Components;
using System.Configuration;

namespace Lumini_Test_DRM
{
    public partial class DrmValidar : System.Web.UI.Page
    {
        string IDDRM { get { return GetQueryStringValue("DocumentID"); } }
        string USER { get { return GetQueryStringValue("Username"); } }
        string PASS { get { return GetQueryStringValue("Userpass"); } }
        string SERVICEID { get { return GetQueryStringValue("ServiceID"); } }
        string DOCUMENTID { get { return GetQueryStringValue("DocumentID"); } }
        string CODE { get { return "f8385a1a065cdb55bf2348d612999011"; } }
        int COPIES { get { return (!GetQueryStringValue("Count").Equals(string.Empty)) ? int.Parse(GetQueryStringValue("Count")) : 0; } }
        bool ISFILEOPEN { get { return (GetQueryStringValue("DocPathUrl") == null) ? false : true; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            string _retVal = string.Empty;
            try
            {
                if (DOCUMENTID.Contains("IAE_"))
                {
                    AuthenticationManager adAuth = new AuthenticationManager(ConfigurationManager.AppSettings["ADPATH"]);
                    if (true == adAuth.IsAuthenticated(USER, PASS))
                    {
                        _retVal = "RetVal=1&ServId=IAE&DocuId=" + DOCUMENTID + "&Perms=1&Code=" + CODE + "&UserTimeOut=10";
                    }
                    else
                    {
                        _retVal = "RetVal=0&Reason=BadUserPwd";
                    }
                }
                else
                {
                    _retVal = (new Validation()).validate(IDDRM, USER, PASS, COPIES, SERVICEID, DOCUMENTID, CODE, ISFILEOPEN);
                }
            }
            catch (Exception ex)
            {
                if (!ex.Source.Equals("DRM"))
                {
                    _retVal = "RetVal=0&Reason=BadUserPwd";
                }
                else
                {
                    _retVal = ex.Message;
                }
            }
            finally
            {
                Response.Write(_retVal);
            }
        }

        string GetQueryStringValue(string value)
        {
            return (Request.QueryString[value] != null) ? Request.QueryString[value] : (Request.Params[value] != null) ? Request.Params[value] : string.Empty;
        }
    }
}
