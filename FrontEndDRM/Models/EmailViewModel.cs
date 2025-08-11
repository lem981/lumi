using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.ComponentModel.DataAnnotations;


namespace FrontEndDRM.Models
{
    public class EmailViewModel 
    {
        [Required(ErrorMessageResourceName = "CampoRequerido", ErrorMessageResourceType = typeof(Resources.Resources))]
        [RegularExpression("^([a-z0-9\\+_\\-]+)(\\.[a-z0-9\\+_\\-]+)*@([a-z0-9\\-]+\\.)+[a-z]{2,6}$",ErrorMessageResourceName = "MailInvalido", ErrorMessageResourceType = typeof(Resources.Resources))]
        [Display(Name = "Email")]
        [DataType(DataType.EmailAddress)]
        public string mail { get; set; }
      
    }
}
