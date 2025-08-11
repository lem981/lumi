using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.ComponentModel.DataAnnotations;


namespace FrontEndDRM.Models
{
    public class LoginViewModel 
    {
        [Required(ErrorMessageResourceName = "UsuarioRequerido", ErrorMessageResourceType = typeof(Resources.Resources))]
        [Display(Name = "Usuario", ResourceType = typeof(Resources.Resources))]
        public String Username { get; set; }

        [Required(ErrorMessageResourceName = "PasswordRequerido", ErrorMessageResourceType = typeof(Resources.Resources))]
        [Display(Name = "Password", ResourceType = typeof(Resources.Resources))]
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }
}
