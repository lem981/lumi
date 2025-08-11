using System;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.DataAccess;
using Lumini.BusinessEntities.Envios;
using System.DirectoryServices.AccountManagement;
using System.Text.RegularExpressions;

namespace Lumini.BusinessLogic.Security
{

    [Serializable()]
    public class SecurityEntity
    {
        public string displayName { get; set; }
        public string WWWHomePage { get; set; }
        public string SAMAccountName { get; set; }
        public string givenName { get; set; }
        public string sn { get; set; }
        public string mail { get; set; }
        public string userPrincipalName { get; set; }
        public string userAccountControl { get; set; }
        public string userPassword { get; set; }
        public string cn { get; set; }
        public string cn1 { get; set; }
        public string description { get; set; }
        public string extensionAttribute2 { get; set; }
    }

    /// <summary>
    /// oo
    /// </summary>
    public class SecurityManager
    {
        #region < Atributos Privados >

        string LADP_PAHT { get { return ConfigurationSettings.AppSettings["LDAP_PATH"]; } }
        string LADP_USER { get { return ConfigurationSettings.AppSettings["LADP_USER"]; } }
        string LADP_PASS { get { return ConfigurationSettings.AppSettings["LADP_PASS"]; } }
        public const string PasswordNeverExpires = "65536";
        public const string AccountActive = "512";

        /// <summary>
        /// Retorno la entidad de conexión a active directory
        /// </summary>
        DirectoryEntry LADP_ROOT { get { return (new DirectoryEntry(LADP_PAHT, LADP_USER, LADP_PASS)); } }

        #endregion < Atributos Privados >

        #region < Metodos Publicos >

        /// <summary>
        /// Retorno los grupos del usuario
        /// pasar el nombre de usuario [domino\usuario]
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public IList<string> GetGroupByUser(string userName)
        {
            return getGroupByUsers(userName);
        }

        /// <summary>
        /// Retorno los roles del usuario delimitado por (,)
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public string GetGrupoByUserDelimitado(string userName)
        {
            return getGroupByUsersDelimitado(userName);
        }

        /// <summary>
        /// Retorno el nombre de lo controles habilitados para el usuario y el formulario
        /// </summary>
        /// <param name="pageName"></param>
        /// <param name="userGroup"></param>
        /// <param name="is_edit"></param>
        /// <param name="is_detele"></param>
        /// <param name="is_new"></param>
        /// <param name="is_owner"></param>
        /// <param name="is_acceso"></param>
        /// <param name="is_venf"></param>
        /// <returns></returns>
        public void ValidarAcciones(string pageName, string userGroup, out bool is_edit, out bool is_detele, out bool is_new, out bool is_owner, out bool is_acceso, out bool is_venf)
        {
            is_edit = false;
            is_detele = false;
            is_new = false;
            is_owner = false;
            is_acceso = false;
            is_venf = false;

            List<Funcion> _lfuncion = (new DataAccess.FuncionDataAccess()).GetListByRol_Funcion(pageName, userGroup);

            var _rEdit = from c in _lfuncion
                         where c.Referencia.Equals("btnEditar")
                         select c.Referencia;

            var _rDelete = from c in _lfuncion
                           where c.Referencia.Equals("btnEliminar")
                           select c.Referencia;

            var _rNew = from c in _lfuncion
                        where c.Referencia.Equals("btnAgregar")
                        select c.Referencia;

            var _rOwner = from c in _lfuncion
                          where c.Referencia.Equals("owner")
                          select c.Referencia;

            var _venf = from c in _lfuncion
                        where c.Referencia.Equals("venf")
                        select c.Referencia;
            
            if (_rEdit.Count() > 0)
                is_edit = true;

            if (_rDelete.Count() > 0)
                is_detele = true;

            if (_rNew.Count() > 0)
                is_new = true;

            if (_rOwner.Count() > 0)
                is_owner = true;

            if (_venf.Count() > 0)
                is_venf = true;

            var _accesso = from acc in _lfuncion
                           where acc.Referencia.TrimEnd().ToLower().Contains(pageName.TrimEnd().ToLower())
                           select acc;

            if (_accesso.Count() > 0)
                is_acceso = true;

        }

        /// <summary>
        /// Aplica la seguridad para los controles genericos
        /// </summary>
        /// <param name="pageName"></param>
        /// <param name="userGroup"></param>
        /// <param name="ctrolName"></param>
        /// <param name="isReadOnly"></param>
        public void ValidarControles(string pageName, string userGroup, string ctrolName, out bool isReadOnly)
        {
            isReadOnly = false;

            List<Funcion> _lfuncion = (new DataAccess.FuncionDataAccess()).GetListByRol_Funcion(pageName, userGroup);

            var _result = from c in _lfuncion
                          where c.Referencia.Equals(ctrolName)
                          select c.Referencia;
            if (_result.Count() > 0)
                isReadOnly = true;

        }

        /// <summary>
        /// Retorno el nombre de usuario sin el dominio
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public string getUsuarioSinDominio(string userName)
        {
            if (userName.Contains(char.Parse("\\")))
                return userName.Split(char.Parse("\\"))[1].ToString();

            return userName;
        }

        /// <param name="userName"></param>
        /// <param name="password"></param>
        public bool VerificarLogIn(string userName, string password)
        {
            bool isValid = false;
            using (PrincipalContext pc = new PrincipalContext(ContextType.Domain, System.Configuration.ConfigurationSettings.AppSettings["AD_DOMINIO"]))
            {
                isValid = pc.ValidateCredentials(userName, password);
            }
            return isValid;
        }

        /// <param name="ADNickname"></param>
        public string GetTipoDNIUsuario(string ADNickname)
        {
            SearchResult result;
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            search.Filter = string.Format("(&(objectClass=user)(objectCategory=person)(SAMAccountName={0}))", ADNickname);
            search.PropertiesToLoad.Add("displayName");
            search.PropertiesToLoad.Add("WWWHomePage");
            search.PropertiesToLoad.Add("SAMAccountName");
            result = search.FindOne();

            if (result != null && result.Properties["WWWHomePage"].Count > 0)
                return (string)result.Properties["WWWHomePage"][0];

            return string.Empty;
        }

        /// <param name="idtipoDoc"></param>
        /// <param name="nroDocumento"></param>
        /// <param name="reemplazarPuntos"></param>
        public string GetUserLogonByDocumento(int idtipoDoc, string nroDocumento, bool reemplazarPuntos)
        {
            TipoDocumento _td = (new TipoDocumentoManager()).Get(idtipoDoc);
            var AcronimoAD = string.Empty;
            if (_td != null)
            {
                AcronimoAD = _td.AcronimoActiveDirectory;
                if (reemplazarPuntos)
                {
                    switch (AcronimoAD)
                    {
                        case "DNI":
                        case "LE":
                        case "LC":
                            nroDocumento = nroDocumento.Replace(".", string.Empty);
                            break;
                    }
                }
            }

            SearchResult result;
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);

            search.Filter = string.Format("(&(objectClass=user)(objectCategory=person)(wWWHomePage={0}#{1}))", AcronimoAD, nroDocumento);
            search.PropertiesToLoad.Add("displayName");
            search.PropertiesToLoad.Add("wWWHomePage");
            search.PropertiesToLoad.Add("userPrincipalName");
            result = search.FindOne();
            IList<string> groupNames = new List<string>();
            if (result != null && result.Properties["userPrincipalName"].Count > 0)
                return (string)result.Properties["userPrincipalName"][0];

            return string.Empty;
        }

        /// <param name="idtipoDoc"></param>
        /// <param name="nroDocumento"></param>
        /// <param name="reemplazarPuntos"></param>
        public string GetUserLogonByDocumentoUserPrincName(int idtipoDoc, string nroDocumento, bool reemplazarPuntos)
        {
            TipoDocumento _td = (new TipoDocumentoManager()).Get(idtipoDoc);
            var AcronimoAD = string.Empty;
            if (_td != null)
            {
                AcronimoAD = _td.AcronimoActiveDirectory;
                if (reemplazarPuntos)
                {
                    switch (AcronimoAD)
                    {
                        case "DNI":
                        case "LE":
                        case "LC":
                            nroDocumento = nroDocumento.Replace(".", string.Empty);
                            break;
                    }
                }
            }

            SearchResult result;
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);

            search.Filter = string.Format("(&(objectClass=user)(objectCategory=person)(wWWHomePage={0}#{1}))", AcronimoAD, nroDocumento);
            search.PropertiesToLoad.Add("displayName");
            search.PropertiesToLoad.Add("wWWHomePage");
            search.PropertiesToLoad.Add("userPrincipalName");
            result = search.FindOne();
            IList<string> groupNames = new List<string>();
            if (result != null && result.Properties["userPrincipalName"].Count > 0)
                return (string)result.Properties["userPrincipalName"][0];

            return string.Empty;
        }

        /// <param name="idtipoDoc"></param>
        /// <param name="nroDocumento"></param>
        public string GetUserLogonByDocumento(int idtipoDoc, string nroDocumento)
        {
            return GetUserLogonByDocumento(idtipoDoc, nroDocumento, true);
        }

        public bool UserIsInGroup(string userName, string group)
        {

            // IList<string> groupNames = new List<string>();
            //groupNames.Add("Lumini_DEV_Administradores");


            SearchResult result;
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            search.Filter = string.Format("(SAMAccountName={0})", getUsuarioSinDominio(userName));
            search.PropertiesToLoad.Add("memberOf");
            result = search.FindOne();
            IList<string> groupNames = new List<string>();
            if (result != null)
            {
                for (int counter = 0; counter < result.Properties["memberOf"].Count; counter++)
                {
                    var _str = from g in ((string)result.Properties["memberOf"][counter]).Split(char.Parse(",")).Cast<string>().ToList()
                               where g.Contains("CN")
                               select g.Replace("CN=", string.Empty);

                    foreach (string _s in _str)
                    {
                        if (_s == group)
                            return true;
                    }
                }
            }
            return false;
        }


        /// <summary>
        /// Retorno la entidad de conexión a active directory
        /// </summary>

        public IList<Secretaria> GetSecretarias()
        {
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            string grupoSecretarias = ConfigurationSettings.AppSettings["GRUPO_SECRETARIAS"].ToString();
            string query = "(&(objectCategory=person)(objectClass=user)(memberOf=*))";
            search.Filter = query;
            search.PropertiesToLoad.Add("memberOf");
            search.PropertiesToLoad.Add("sn");
            search.PropertiesToLoad.Add("givenName");
            search.PropertiesToLoad.Add("mail");
            search.PropertiesToLoad.Add("fullName");
            search.PropertiesToLoad.Add("SAMAccountName");
            SearchResultCollection mySearchResultColl = search.FindAll();
            IList<Secretaria> secretarias = new List<Secretaria>();
            foreach (SearchResult result in mySearchResultColl)
            {
                foreach (string prop in result.Properties["memberOf"])
                {
                    if (prop.Contains(grupoSecretarias))
                    {
                        var secretaria = new Secretaria();


                        secretaria.Apellido = result.Properties["SN"].Count > 0 ? result.Properties["SN"][0].ToString() : string.Empty;
                        secretaria.Nombre = result.Properties["givenName"].Count > 0 ? result.Properties["givenName"][0].ToString() : string.Empty;
                        secretaria.EMail = result.Properties["mail"].Count > 0 ? result.Properties["mail"][0].ToString() : string.Empty;
                        secretaria.NombreCompleto = secretaria.Nombre.Trim() + " " + secretaria.Apellido.Trim();
                        secretaria.NickAD = result.Properties["SAMAccountName"].Count > 0 ? result.Properties["SAMAccountName"][0].ToString().Substring(result.Properties["SAMAccountName"][0].ToString().IndexOf("\\") + 1) : string.Empty;
                        secretaria.DataValue = secretaria.EMail + "|" + secretaria.NickAD;
                        secretarias.Add(secretaria);

                    }
                }
            }

            return secretarias;
        }


        /// <summary>
        /// Retorno la entidad de conexión a active directory
        /// </summary>

        public IList<Secretaria> GetAprobadoresDRM()
        {
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            string grupoSecretarias = ConfigurationSettings.AppSettings["App_Lumini_Aprobadores_Drm"].ToString();
            string query = "(&(objectCategory=person)(objectClass=user)(memberOf=*))";
            search.Filter = query;
            search.PropertiesToLoad.Add("memberOf");
            search.PropertiesToLoad.Add("sn");
            search.PropertiesToLoad.Add("givenName");
            search.PropertiesToLoad.Add("mail");
            search.PropertiesToLoad.Add("fullName");
            search.PropertiesToLoad.Add("SAMAccountName");
            SearchResultCollection mySearchResultColl = search.FindAll();
            IList<Secretaria> secretarias = new List<Secretaria>();
            foreach (SearchResult result in mySearchResultColl)
            {
                foreach (string prop in result.Properties["memberOf"])
                {
                    if (prop.Contains(grupoSecretarias))
                    {
                        var secretaria = new Secretaria();
                        
                        secretaria.Apellido = result.Properties["SN"].Count > 0 ? result.Properties["SN"][0].ToString() : string.Empty;
                        secretaria.Nombre = result.Properties["givenName"].Count > 0 ? result.Properties["givenName"][0].ToString() : string.Empty;
                        secretaria.EMail = result.Properties["mail"].Count > 0 ? result.Properties["mail"][0].ToString() : string.Empty;
                        secretaria.NombreCompleto = secretaria.Nombre.Trim() + " " + secretaria.Apellido.Trim();
                        secretaria.NickAD = result.Properties["SAMAccountName"].Count > 0 ? result.Properties["SAMAccountName"][0].ToString().Substring(result.Properties["SAMAccountName"][0].ToString().IndexOf("\\") + 1) : string.Empty;
                        secretaria.DataValue = secretaria.EMail + "|" + secretaria.NickAD;
                        secretarias.Add(secretaria);
                    }
                }
            }

            return secretarias;
        }

        /// <summary>
        /// Genera Mail del Grupo según el tipo de programa
        /// </summary>
        /// <param name="IdPrograma"></param>
        /// <param name="NombrePrograma"></param>
        /// <param name="LineaPrograma"></param>
        /// <param name="TipoProducto"></param>
        /// <param name="edicion"></param>
        /// <returns></returns>
        public string GenerarMailGrupo(string IdPrograma, string NombrePrograma, string LineaPrograma, string TipoProducto, string edicion)
        {
            string nombreGrupo = GenerarNombreGrupo(IdPrograma, NombrePrograma, LineaPrograma, TipoProducto, edicion);
            nombreGrupo = nombreGrupo.Replace(" ", "").Replace("-", "").Replace(".", "");

            return nombreGrupo.ToLower() + "@" + ConfigurationSettings.AppSettings["DOMINIO_IAE"].ToString();
        }
        
        /// <summary>
        /// Genera Nombre del Grupo según el tipo de programa
        /// Master: 
        ///         Formato: [Nombre Unico] (64 carácteres máximo)
        /// NO Master:
        ///         Formato: [PACID][Nombre Unico](64 carácteres máximo)
        /// </summary>
        /// <param name="IdPrograma"></param>
        /// <param name="NombrePrograma"></param>
        /// <param name="LineaPrograma"></param>
        /// <param name="TipoProducto"></param>
        /// <param name="edicion"></param>
        /// <returns></returns>
        public string GenerarNombreGrupo(string IdPrograma, string NombrePrograma, string LineaPrograma, string TipoProducto, string edicion)
        {
            string programa = NombrePrograma.ToUpper();

            string value = string.Empty;


            //Genero por tipo de producto
            switch (TipoProducto.ToUpper())
            {
                case "EMBA":
                    
                        value = NombrePrograma.ToUpper().TrimEnd();

                    break;

                case "MBA":

                    value = "MBA " + edicion;
                    break;

                case "RISK":
                case "IFREI":
                case "SUMA":
                case "DPME":
                case "PDD":
                case "PAD":
                case "CONFYE":
                case "MASTERING":

                    Regex r     = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                    Regex r2    = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                    Match m     = r.Match(NombrePrograma.ToUpper());
                    Match m2    = r2.Match(NombrePrograma.ToUpper());

                    if (m.Success)
                        programa = programa.Substring(0, programa.Length - 4);

                    if (m2.Success)
                        programa = programa.Substring(0, programa.Length - 5);

                    if (programa.Length > 55)
                        programa = programa.Substring(0, 55);

                    value = programa.ToUpper().TrimEnd() + " " + edicion;

                    break;
            }

            //retorno el valor si entro por la validacion de linea de producto
            if (!string.IsNullOrEmpty(value))
                return value;
            
            //Genero por Liena de Producto
            switch (LineaPrograma.ToUpper())
            {
                case "FOCALIZADO":

                    Regex r = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                    Regex r2 = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                    Match m = r.Match(NombrePrograma.ToUpper());
                    Match m2 = r2.Match(NombrePrograma.ToUpper());

                    if (m.Success)
                        programa = programa.Substring(0, programa.Length - 4);

                    if (m2.Success)
                        programa = programa.Substring(0, programa.Length - 5);

                    if (programa.Length > 55)
                        programa = programa.Substring(0, 55);

                    value = programa.ToUpper().TrimEnd() + " " + edicion;

                    break;

                case "EXTENSION":

                    r = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                    r2 = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                    m = r.Match(NombrePrograma.ToUpper());
                    m2 = r2.Match(NombrePrograma.ToUpper());

                    if (m.Success)
                        programa = programa.Substring(0, programa.Length - 4);

                    if (m2.Success)
                        programa = programa.Substring(0, programa.Length - 5);

                    if (programa.Length > 55)
                        programa = programa.Substring(0, 55);

                    value = programa.ToUpper().TrimEnd() + " " + edicion;

                    break;

                case "A MEDIDA"://INCOMPANY

                    if (TipoProducto.Contains('-'))
                    {
                        string[] arr;
                        arr = TipoProducto.ToUpper().Split('-');

                        value = arr[1].ToUpper().TrimEnd() + " " + edicion;
                    }

                    break;

                case "ACTIVIDADES DE CENTROS":
                case "SEMINARIO":

                    if (NombrePrograma.ToUpper().Contains("NAVES"))
                    {
                        value = NombrePrograma.ToUpper().TrimEnd();
                    }
                    else
                    {
                        r = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                        r2 = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                        m = r.Match(NombrePrograma.ToUpper());
                        m2 = r2.Match(NombrePrograma.ToUpper());

                        if (m.Success)
                            programa = programa.Substring(0, programa.Length - 4);

                        if (m2.Success)
                            programa = programa.Substring(0, programa.Length - 5);

                        if (programa.Length > 55)
                            programa = programa.Substring(0, 55);

                        value = programa.ToUpper().TrimEnd() + " " + edicion;
                    }

                    break;
            }

            //Si no valida con niguno
            if (string.IsNullOrEmpty(value))
            {
                Regex r = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                Regex r2 = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                Match m = r.Match(NombrePrograma.ToUpper());
                Match m2 = r2.Match(NombrePrograma.ToUpper());

                if (m.Success)
                    programa = programa.Substring(0, programa.Length - 4);

                if (m2.Success)
                    programa = programa.Substring(0, programa.Length - 5);

                if (programa.Length > 55)
                    programa = programa.Substring(0, 55);

                value = programa.ToUpper().TrimEnd() + " " + edicion;
            }

            return value;
        }


        /// <summary>
        /// Genera la ruta de OU segun el programa

        /// </summary>
        /// <param name="IdPrograma"></param>
        /// <param name="NombrePrograma"></param>
        /// <param name="TipoPrograma"></param>
        /// <returns></returns>
        public string[] GenerarOU(string IdPrograma, string NombrePrograma, string LineaProducto, string TipoProducto, string edicion)
        {
            List<string> values = new List<string>();

            values.Add(LineaProducto.ToUpper());
            values.Add(TipoProducto.ToUpper());

            //Valido por Tipo de Producto
            switch (TipoProducto.ToUpper())
            {
                case "EMBA":

                    string[] arr;
                    if (NombrePrograma.ToUpper().Contains("EMBA REGIONAL"))
                    {
                        arr = NombrePrograma.Split(' ');

                        values.Add(arr[0].ToUpper().TrimEnd() + " " + arr[1].ToUpper().TrimEnd());
                        values.Add(arr[2].ToUpper().TrimEnd() + " " + edicion);
                    }
                    if (NombrePrograma.ToUpper().Contains("EMBA BAIRES"))
                    {
                        arr = NombrePrograma.Split(' ');

                        values.Add(arr[0].ToUpper().TrimEnd() + " " + arr[1].ToUpper().TrimEnd());
                        values.Add(arr[2].ToUpper().TrimEnd() + " " + edicion);
                    }
                    if (NombrePrograma.ToUpper().Contains("EMBA") && !NombrePrograma.ToUpper().Contains("REGIONAL") && !NombrePrograma.ToUpper().Contains("BAIRES"))
                    {
                        arr = NombrePrograma.Split(' ');

                        values.Add(arr[0].ToUpper().TrimEnd() + " " + arr[1].ToUpper().TrimEnd());
                        values.Add(edicion);
                    }

                    break;

                case "DPME":

                    arr = NombrePrograma.Split(' ');

                    values.Add(arr[0].ToUpper() + " " + arr[1].ToUpper());
                    values.Add(edicion);

                    break;

                case "PDD":

                    if (NombrePrograma.ToUpper().Contains("PDD"))
                    {
                        arr = NombrePrograma.Split(' ');

                        values.Add(arr[0].ToUpper() + " " + arr[1].ToUpper());
                        values.Add(edicion);

                        break;
                    }

                    values.Add(NombrePrograma);
                    values.Add(edicion);

                    break;

                case "MBA":
                case "PDE":
                case "PAD":

                    values.Add(edicion);

                    if (NombrePrograma.ToUpper().Contains("PAD REGIONAL"))
                        values.Add("PAD REGIONAL");

                    break;
                    
                case "PADLA":
                case "CONFYE":
                case "EXTENSION":
                case "GIP":
                case "INTERNACIONALES":
                case "MASTERING":

                    string programa = NombrePrograma.ToUpper();

                    Regex r = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                    Regex r2 = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                    Match m = r.Match(programa);
                    Match m2 = r2.Match(programa);

                    if (m.Success)
                        programa = programa.Substring(0, programa.Length - 4);

                    if (m2.Success)
                        programa = programa.Substring(0, programa.Length - 5);

                    if (programa.Length > 59)
                        programa = programa.Substring(0, 59);
                    
                    values.Add(programa + " " + edicion);

                    break;
            }

            //retorno el valor si entro por la validacion de linea de producto
            if (values.Count() > 2)
                return values.ToArray();


            //Valido por Linea de Producto
            switch (LineaProducto.ToUpper())
            {
                case "A MEDIDA"://INCOMPANY

                    string[] arr = TipoProducto.ToUpper().Split('-');

                    values.Add(arr[1].ToUpper() + " " + edicion);

                    break;

                case "FOCALIZADO":
                case "ACTIVIDADES DE CENTROS":
                case "SEMINARIO":

                    if (NombrePrograma.ToUpper().Contains("NAVES"))
                    {
                        values.Add(NombrePrograma.ToUpper());
                    }
                    else
                    {
                        string programa = NombrePrograma.ToUpper();

                        Regex r = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                        Regex r2 = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                        Match m = r.Match(programa);
                        Match m2 = r2.Match(programa);

                        if (m.Success)
                            programa = programa.Substring(0, programa.Length - 4);

                        if (m2.Success)
                            programa = programa.Substring(0, programa.Length - 5);

                        if (programa.Length > 59)
                            programa = programa.Substring(0, 59);


                        values.Add(programa + " " + edicion);

                        break;

                    }

                    break;

            }

            //Si no valida con niguno
            if (values.Count <= 2)
            {
                string programa = NombrePrograma.ToUpper();

                Regex r = new Regex(@"(.)+(\s)+(\d{4})", RegexOptions.IgnoreCase);
                Regex r2 = new Regex(@"(.)+(\s)+(\d\d/\d\d)", RegexOptions.IgnoreCase);
                Match m = r.Match(programa);
                Match m2 = r2.Match(programa);

                if (m.Success)
                    programa = programa.Substring(0, programa.Length - 4);

                if (m2.Success)
                    programa = programa.Substring(0, programa.Length - 5);

                if (programa.Length > 59)
                    programa = programa.Substring(0, 59);

                // values.Add(LineaProducto.ToUpper());
                values.Add(programa.ToUpper() + " " + edicion);
            }

            return values.ToArray();
        }

        /// <summary>
        /// Genera ADNickName
        ///         Formato: [Primer Nombre].[PrimerApellido][Opcional:N°Incremental]
        ///         Ejemplo: Facundo Guillermo Martinez Rodriguez
        ///                  Facundo.Martinez
        ///         En caso de existir el ADNickName en el AD con otro DNI, se agrega numero incremental al final
        ///                 Facundo.Martinez1
        ///                 Facundo.Martinez2
        ///                 Facundo.Martinez3
        /// </summary>
        /// <param name="destinatario"></param>
        /// <returns></returns>
        public string GenerarADNickName(Destinatario destinatario)
        {
            return GenerarADNickName(destinatario, 0);
        }

        private string GenerarADNickName(Destinatario destinatario, int numero)
        {
            string ADNickName = string.Empty;
            string LastName   = string.Empty;

            if (string.IsNullOrEmpty(destinatario.Nombre) || string.IsNullOrEmpty(destinatario.Apellido))
                return null;

            //Transformo el apellido dependiendo si tiene apellido compuesto o no.
            string Apellido = GenerarApellido(destinatario.Apellido).Trim();

            string[] arr_nombre = destinatario.Nombre.Split(' ');
            string nombre       = arr_nombre[0].Trim();
            int ln              = nombre.Length + Apellido.Length;
            if (numero != 0)
            {
                string username = HelperString.FirstLetterToUpper(nombre.ToLower()) + "." + HelperString.FirstLetterToUpper(Apellido.ToLower());
                if (ln > 18)
                {
                    ADNickName  = username.Substring(0, 19);
                    ADNickName += numero.ToString();
                }
                else
                {
                    ADNickName += username + numero.ToString();
                }

                LastName    = destinatario.Apellido + numero.ToString();
            }
            else
            {
                string username = HelperString.FirstLetterToUpper(nombre.ToLower()) + "." + HelperString.FirstLetterToUpper(Apellido.ToLower());
                if (ln > 19)
                {
                    ADNickName = username.Substring(0, 20);
                }
                else
                    ADNickName = username;

                LastName    = destinatario.Apellido;
            }

            if (!ExisteUsuario(ADNickName))
            {
                return HelperString.EliminarCaracteresEspeciales(ADNickName);
            }

            //Se limita a 64 caráteres porque es el máximo valor que acepta el AD
            return GenerarADNickName(destinatario, numero + 1);
        }

        /// <summary>
        /// Genera GenerarCN

        /// </summary>
        /// <param name="Destinatario"></param>
        /// <param name="Numero"></param>
        /// <returns></returns>
        public string GenerarCN(Destinatario destinatario)
        {
           return GenerarCN(destinatario, 0);
        }

        private string GenerarCN(Destinatario destinatario, int numero)
        {
            string ADNickName = string.Empty;
            string LastName = string.Empty;

            if (string.IsNullOrEmpty(destinatario.Nombre) || string.IsNullOrEmpty(destinatario.Apellido))
                return null;

            //Transformo el apellido dependiendo si tiene apellido compuesto o no.
            string Apellido = GenerarApellido(destinatario.Apellido);

            int ln = destinatario.Nombre.Length + Apellido.Length;
            if (numero != 0)
            {
                string username = destinatario.Nombre.ToLower() + "." + Apellido.ToLower();
                if (ln > 18)
                {
                    ADNickName = username.Substring(0, 19);
                    ADNickName += numero.ToString();
                }
                else
                    ADNickName += username + numero.ToString();
                
                LastName = destinatario.Apellido + numero.ToString();
            }
            else
            {
                string username = destinatario.Nombre.ToLower() + "." + Apellido.ToLower();
                if (ln > 19)
                    ADNickName = username.Substring(0, 20);
                else
                    ADNickName = username;

                LastName = destinatario.Apellido;
            }

            if (!ExisteUsuario(ADNickName))
                return HelperString.EliminarCaracteresEspecialesExceptoApostrofes(HelperString.FirstLetterToUpper(destinatario.Nombre) + " " + HelperString.FirstLetterToUpper(LastName));
            
            if (GetUserCN(ADNickName) == destinatario.Nombre + " " + LastName)
                return GenerarCN(destinatario, numero + 1);
          
            return HelperString.EliminarCaracteresEspecialesExceptoApostrofes(HelperString.FirstLetterToUpper(destinatario.Nombre) + " " + HelperString.FirstLetterToUpper(LastName));
        }

        /// <param name="apellido"></param>
        public string GenerarApellido(string apellido)
        {
            string[] str_excepciones = ConfigurationSettings.AppSettings["EXCEPCIONES_APELLIDO"].Split('|');
            string[] str_apellido = apellido.ToLower().Split(' ');

            apellido = str_apellido[0];
            int i = 1;
            foreach (string ap in str_apellido)
            {
                if (str_excepciones.Contains(ap))
                    apellido += str_apellido[i];
                i++;
            }

            return HelperString.EliminarCaracteresEspeciales(HelperString.FirstLetterToUpper(apellido));
        }

        /// <param name="destinatario"></param>
        /// <param name="LineaProducto"></param>
        /// <param name="TipoProducto"></param>
        /// <param name="Programa"></param>
        /// <param name="nombreGrupo"></param>
        public SecurityEntity GenerarUsuario(Destinatario destinatario, string LineaProducto, string TipoProducto, string Programa, string nombreGrupo)
        {
            SecurityEntity security = new SecurityEntity();

            destinatario.Nombre         = HelperString.EliminarCaracteresEspeciales(HelperString.FirstLetterToUpper(destinatario.Nombre));
            destinatario.Apellido       = HelperString.EliminarCaracteresEspecialesExceptoApostrofes(HelperString.FirstLetterToUpper(destinatario.Apellido));
            destinatario.SegundoNombre  = HelperString.EliminarCaracteresEspeciales(HelperString.FirstLetterToUpper(destinatario.SegundoNombre));
            destinatario.EMail          = HelperString.EliminarCaracteresEspeciales(destinatario.EMail);
            destinatario.ADNickName     = GenerarADNickName(destinatario);
            
            security.SAMAccountName     = destinatario.ADNickName;
            security.givenName          = destinatario.Nombre;
            if (!string.IsNullOrEmpty(destinatario.SegundoNombre))
                security.givenName += " " + destinatario.SegundoNombre;
            security.sn                 = destinatario.Apellido;
            security.mail               = GenerarMail(destinatario, LineaProducto, TipoProducto, Programa, destinatario.ADNickName);
            security.WWWHomePage        = destinatario.TipoDocumento + "#" + destinatario.Documento;
            security.userPrincipalName  = GenerarUserPrincipalName(destinatario, LineaProducto, TipoProducto, Programa, destinatario.ADNickName);
            security.userAccountControl = SecurityManager.AccountActive;
            security.userPassword       = SecurityManager.GenerarPassword(destinatario.Nombre, destinatario.Documento);
            security.cn                 = HelperString.EliminarCaracteresEspecialesExceptoApostrofes(HelperString.FirstLetterToUpper(destinatario.Nombre) + " " + HelperString.FirstLetterToUpper(destinatario.Apellido));
            security.cn1                = GenerarCN(destinatario);
            security.displayName        = security.cn;
            security.description        = nombreGrupo;
            security.extensionAttribute2 = destinatario.EMail;

            //termino de conformar el userPrincipalName que se guardará en el ADNickName
            destinatario.ADNickName = security.userPrincipalName;
            return security;
        }

        /// <param name="destinatario"></param>
        /// <param name="LineaProducto"></param>
        /// <param name="TipoProducto"></param>
        /// <param name="Programa"></param>
        public string GenerarUserPrincipalName(Destinatario destinatario, string LineaProducto, string TipoProducto, string Programa, string sAMAccountName)
        {
            var value = string.Empty;
            switch (LineaProducto.ToUpper())
            {
                case "MASTER":
                    value = sAMAccountName + "@" + ConfigurationSettings.AppSettings["DOMINIO_ALUMNI"].ToString();
                    break;
                case "EJECUTIVO":
                    if (TipoProducto.ToUpper() == "MASTERING" && Programa.ToUpper().Contains("IN"))
                        value = sAMAccountName + "@" + ConfigurationSettings.AppSettings["DOMINIO_ALUMNI"].ToString();
                    else
                        value = sAMAccountName + "@" + ConfigurationSettings.AppSettings["DOMINIO_CAMPUS"].ToString();
                    break;
                default:
                    value = sAMAccountName + "@" + ConfigurationSettings.AppSettings["DOMINIO_CAMPUS"].ToString();
                    break;
            }

            return value;
        }

        public string GenerarMail(Destinatario destinatario, string LineaProducto, string TipoProducto, string Programa, string sAMAccountName)
        {
            var value = string.Empty;
            switch (LineaProducto.ToUpper())
            {
                case "MASTER":
                    value = sAMAccountName + "@" + ConfigurationSettings.AppSettings["DOMINIO_ALUMNI"].ToString();
                    break;
                case "EJECUTIVO":
                    if (TipoProducto.ToUpper() == "MASTERING" && Programa.ToUpper().Contains("IN"))
                        value = sAMAccountName + "@" + ConfigurationSettings.AppSettings["DOMINIO_ALUMNI"].ToString();
                    else
                        value = destinatario.EMail;
                    break;
                default:
                    value = destinatario.EMail;
                    break;
            }

            return value;
        }

        public bool IsMailAlumni(string mail)
        {
            string[] mails = mail.Split('@');
            if (mails[1].ToLower() == ConfigurationSettings.AppSettings["DOMINIO_ALUMNI"].ToString().ToLower())
                return true;
            
            return false;
        }

        public bool IsDomainIAE(string userPrincipalName)
        {   
            string[] userPrinName = userPrincipalName.Split('@');
            if (userPrinName[1].ToLower() == ConfigurationSettings.AppSettings["DOMINIO_IAE"].ToString().ToLower())
                return true;
            
            return false;
        }

        public bool IsDomainUA(string mail)
        {
            string[] mails = mail.Split('@');
            if (mails[1].ToLower() == ConfigurationSettings.AppSettings["DOMINIO_UA"].ToString().ToLower())
                return true;
            
            return false;
        }

        public bool IsCompanyUA(string company)
        {
            if (company.ToUpper() == ConfigurationSettings.AppSettings["COMPANY_UA"].ToString().ToUpper())
            return true;

            return false;
        }
        
        #endregion < Metodos Publicos >

        #region < Metodos Privados >

        /// <summary>
        /// Get all Group for UserName
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        IList<string> getGroupByUsers(string userName)
        {
            List<string> groupNames = new List<string>();
            groupNames.Add("Lumini_DEV_Administradores");
            return groupNames;
            
            /*
            SearchResult result;
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            search.Filter = string.Format("(SAMAccountName={0})", getUsuarioSinDominio(userName));
            search.PropertiesToLoad.Add("memberOf");
            result = search.FindOne();
            IList<string> groupNames = new List<string>();
            if (result != null)
            {
                for (int counter = 0; counter < result.Properties["memberOf"].Count; counter++)
                {
                    var _str = from g in ((string)result.Properties["memberOf"][counter]).Split(char.Parse(",")).Cast<string>().ToList()
                               where g.Contains("CN")
                               select g.Replace("CN=", string.Empty);

                    foreach (string _s in _str)
                        groupNames.Add(_s);
                }
            }
            return groupNames;
            */
        }
           
        /// <summary>
        /// Get all Group for UserName
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        string getGroupByUsersDelimitado(string userName)
        {
            string groupNamesy = "Lumini_DEV_Administradores";
            return groupNamesy;

            SearchResult result;
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            search.Filter = string.Format("(SAMAccountName={0})", getUsuarioSinDominio(userName));
            search.PropertiesToLoad.Add("memberOf");
            result = search.FindOne();
            string groupNames = string.Empty;
            if (result != null)
            {
                for (int counter = 0; counter < result.Properties["memberOf"].Count; counter++)
                {
                    var _str = from g in ((string)result.Properties["memberOf"][counter]).Split(char.Parse(",")).Cast<string>().ToList()
                               where g.Contains("CN")
                               select g.Replace("CN=", string.Empty);

                    foreach (string _s in _str)
                        groupNames += string.Format("{0}|", _s);
                }
            }

            return groupNames;
        }

        private DirectoryEntry getDirectoryEntry()
        {
            string domainAndUsername = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
            DirectoryEntry entry = new DirectoryEntry(ConfigurationSettings.AppSettings["LDAP_PATH"], domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

            return entry;
        }

        public string GetUserByLogonName(string logonname)
        {
            string[] result = logonname.Split('\\');

            return result[result.Length - 1];
        }

        public string GetDisplayName(string userName)
        {
            string displayName = string.Empty;
            return  "Mariano aluzzo";

            DirectorySearcher search = new DirectorySearcher(getDirectoryEntry());
            userName = GetUserByLogonName(userName);
            search.Filter = string.Format("(SAMAccountName={0})", getUsuarioSinDominio(userName));
            search.PropertiesToLoad.Add("displayName");
            SearchResult result = search.FindOne();

            if (result != null)
            {
                displayName = result.Properties["displayName"][0].ToString();
            }
            return displayName;
        }

        ///  <param name="nombre"></param>
        ///  <param name="documento"></param>
        ///  <param name="simbolo"></param>
        public static string GenerarPassword(string nombre, string documento, string simbolo = "$#$")
        {
            string passw    = string.Empty;
            nombre          = HelperString.EliminarCaracteresEspeciales(nombre);
            string[] s      = nombre.Split(' ');
            passw           = HelperString.FirstLetterToUpper(HelperString.Reverse(s[0].Remove(s[0].Length - 1).ToLower())) + simbolo + HelperString.GetLast(documento, 4) + simbolo;

            return passw;
        }

        /// <summary>
        /// Valida si existe el usuario en el AD
        /// </summary>
        /// <param name="userPrincipalName"></param>
        ///  <param name="tipoDni"></param>
        ///  <param name="dni"></param>
        ///  <param name="mail"></param>
        public bool ExisteUsuario(string userPrincipalName, string tipoDni, string dni, string mail)
        {
            DirectoryEntry entry = getDirectoryEntry();

            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(userPrincipalName=" + userPrincipalName + ")";
            search.PropertiesToLoad.Add("cn");
            search.PropertiesToLoad.Add("wWWHomePage");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return false;

            foreach (SearchResult result in results)
            {
                if (null == result)
                    continue;

                if (result.Properties["wWWHomePage"].Count > 0)
                {
                    wWWHomePage = result.Properties["wWWHomePage"][0].ToString();

                    if (string.IsNullOrEmpty(wWWHomePage))
                        continue;

                    String[] arrDni = wWWHomePage.Split('#');

                    if (arrDni[0] == tipoDni && arrDni[1] == dni)
                        return true;
                }
                    
                //Si no tiene dni, asociado se fija si existe por el mail
                search.Filter = "(mail=" + mail + ")";
                search.PropertiesToLoad.Add("cn");
                search.PropertiesToLoad.Add("wWWHomePage");
                SearchResultCollection results2 = search.FindAll();

                foreach (SearchResult result1 in results2)
                {
                    if (null != result1)
                        return true;
                }

                search.Filter = "(extensionAttribute2=" + mail + ")";
                search.PropertiesToLoad.Add("cn");
                search.PropertiesToLoad.Add("wWWHomePage");
                SearchResultCollection results3 = search.FindAll();

                foreach (SearchResult resultMail in results3)
                {
                    if (null != resultMail)
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Valida si existe el usuario en el AD
        /// </summary>
        /// <param name="userName"></param>
        public bool ExisteUsuario(string userName)
        {
            DirectoryEntry entry = getDirectoryEntry();

            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("cn");
            search.PropertiesToLoad.Add("wWWHomePage");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return false;

            return true;
        }

        /// <summary>
        /// Valida si existe el usuario en el AD
        /// </summary>
        /// <param name="userName"></param>
        public string GetUserCN(string userName)
        {
            string cn = string.Empty;
            DirectoryEntry entry = getDirectoryEntry();

            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("cn");
            SearchResult result = search.FindOne();


            if (result == null)
                return string.Empty;

            cn = result.Properties["cn"][0].ToString();

            return cn;
        }

        /// <summary>
        /// Valida si existe el usuario en el AD
        /// </summary>
        /// <param name="userName"></param>
        ///  <param name="tipoDni"></param>
        ///  <param name="dni"></param>
        public bool ExisteUsuario(string tipoDni, string dni)
        {
            DirectoryEntry entry = getDirectoryEntry();

            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(wWWHomePage=" + tipoDni + "#" + dni + ")";
            search.PropertiesToLoad.Add("cn");
            SearchResult result = search.FindOne();

            if (result != null)
                return true;

            return false;
        }

        /// <summary>
        /// Obtener Adnickname del usuario en el AD
        /// </summary>
        /// <param name="email"></param>
        ///  <param name="tipoDni"></param>
        ///  <param name="dni"></param>
        public string GetADNickName(string tipoDni, string dni, string email)
        {
            DirectoryEntry entry = getDirectoryEntry();
            string SAMAccountName = string.Empty;

            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(wWWHomePage=" + tipoDni + "#" + dni + ")";
            search.PropertiesToLoad.Add("SAMAccountName");
            SearchResult result = search.FindOne();

            if (result != null)
                SAMAccountName = result.Properties["SAMAccountName"][0].ToString();
            else
            {
                search.Filter = "(mail=" + email + ")";
                search.PropertiesToLoad.Add("SAMAccountName");
                SearchResult result2 = search.FindOne();
                if (result2 != null)
                    SAMAccountName = result2.Properties["SAMAccountName"][0].ToString();
                else
                {
                    search.Filter = "(extensionAttribute2=" + email + ")";
                    search.PropertiesToLoad.Add("SAMAccountName");
                    SearchResult result3 = search.FindOne();
                    if (result3 == null)
                        return string.Empty;

                    SAMAccountName = result3.Properties["SAMAccountName"][0].ToString();
                }
            }

            return SAMAccountName;
        }

        /// <summary>
        /// Obtener UserPrincipalName del usuario en el AD
        /// </summary>
        /// <param name="email"></param>
        ///  <param name="tipoDni"></param>
        ///  <param name="dni"></param>
        public string GetADUserPrincipalName(string tipoDni, string dni, string email)
        {
            DirectoryEntry entry = getDirectoryEntry();
            string userPrincipalName = string.Empty;
            
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(wWWHomePage=" + tipoDni + "#" + dni + ")";
            search.PropertiesToLoad.Add("userPrincipalName");
            SearchResult result = search.FindOne();

            if (result != null)
                userPrincipalName = result.Properties["userPrincipalName"][0].ToString();
            else
            {
                search.Filter = "(mail=" + email + ")";
                search.PropertiesToLoad.Add("userPrincipalName");
                SearchResult result2 = search.FindOne();
                if (result2 != null)
                    userPrincipalName = result2.Properties["userPrincipalName"][0].ToString();
                else
                {
                    search.Filter = "(extensionAttribute2=" + email + ")";
                    search.PropertiesToLoad.Add("userPrincipalName");
                    SearchResult result3 = search.FindOne();
                    if (result3 == null)
                        return string.Empty;

                    userPrincipalName = result3.Properties["userPrincipalName"][0].ToString();
                }
            }

            return userPrincipalName;
        }


        /// <summary>
        /// Obtener UserPrincipalName del usuario en el AD
        /// </summary>
        /// <param name="userName"></param>
        public string GetADUserPrincipalName(string userName)
        {
            DirectoryEntry entry = getDirectoryEntry();

            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("userPrincipalName");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return string.Empty;

            foreach (SearchResult result in results)
            {
                if (null == result)
                    continue;

                if (result.Properties["userPrincipalName"].Count > 0)
                    return result.Properties["userPrincipalName"][0].ToString();
            }

            return string.Empty;
        }

        /// <summary>
        /// Valida si existe el grupo en el AD
        /// </summary>
        /// <param name="grupo"></param>
        public bool ExisteGrupo(string grupo)
        {
            grupo = HelperString.EliminarCaracteresEspeciales(grupo);
            DirectoryEntry de = getDirectoryEntry();

            //create instance fo the direcory searcher
            DirectorySearcher deSearch = new DirectorySearcher();

            //set the search filter

            deSearch.SearchRoot = de;
            deSearch.PropertiesToLoad.Add("cn");
            deSearch.Filter = "(&(objectClass=group)(cn=" + grupo + "))";

            //find the first instance
            SearchResult result = deSearch.FindOne();

            if (result != null)
                return true;

            return false;
        }

        /// <summary>
        /// Agrega un grupo en el AD
        /// </summary>
        /// <param name="grupo"></param>
        /// <param name="ous"></param>
        /// <param name="lineaProducto"></param>
        /// <param name="tipoProducto"></param>
        public bool AgregarGrupo(string grupo, string[] ous, string lineaProducto, string tipoProducto, string mail)
        {
            try
            {
                grupo = HelperString.EliminarCaracteresEspeciales(grupo);
                DirectoryEntry de = getDirectoryEntry();

                foreach (string ou in ous)
                    de = de.Children.Find("OU=" + HelperString.EliminarCaracteresEspeciales(ou));

                // create group entry
                DirectoryEntry group = de.Children.Add("CN=" + grupo, "group");

                // Set the group type to a secured domain local group.
                group.Properties["name"].Value = grupo;
                group.Properties["displayName"].Value = grupo;
                group.Properties["mail"].Value = mail;
                group.Properties["groupType"].Value = 2;

                if (grupo.Length <= 60)
                    group.Properties["SAMAccountName"].Value = grupo;
                else
                    group.Properties["SAMAccountName"].Value = grupo.Substring(0, 60);
                
                // Commit the new group to the directory.
                group.CommitChanges();

                //
                //Se agrega el grupo como miembro de:
                //
                var memberof = string.Empty;
                switch (lineaProducto.ToUpper())
                {
                    case "INCOMPANY":
                    case "FOCALIZADO":
                        memberof = "IAE-ALUMNOS-INC_FOC";
                        break;
                    default:
                        memberof = "IAE-ALUMNOS";
                        break;
                }

                AgregaGrupoEnGrupo(group.Properties["SAMAccountName"].Value.ToString(), memberof);
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo agregar el grupo " + grupo + " al AD. -> " + ex.Message);
            }

            return true;
        }

        /// <summary>
        /// Activar un usuario en el AD
        /// </summary>
        /// <param name="SAMAccountName"></param>
        public bool ActivarUsuario(string SAMAccountName)
        {
            try
            {
                DirectoryEntry entry = getDirectoryEntry();

                string wWWHomePage = string.Empty;
                //Bind to the native AdsObject to force authentication.
                object obj = entry.NativeObject;

                DirectorySearcher search = new DirectorySearcher(entry);

                search.Filter = "(SAMAccountName=" + SAMAccountName + ")";
                SearchResult result = search.FindOne();

                if (result == null)
                    return false;

                string domainAndUsername = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
                DirectoryEntry en = new DirectoryEntry(result.Path, domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

                en.Properties["userAccountControl"].Value = SecurityManager.AccountActive;
                en.CommitChanges();

            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo activar el usuario en el AD.  -> " + ex.Message);
            }

            return true;
        }

        /// <summary>
        /// Actualiza un usuario en el AD
        /// </summary>
        /// <param name="entity"></param>
        public bool ActualizarUsuario(SecurityEntity entity, string userPrincipalName)
        {
            try
            {
                DirectoryEntry entry = getDirectoryEntry();

                string wWWHomePage = string.Empty;
                //Bind to the native AdsObject to force authentication.
                object obj = entry.NativeObject;

                DirectorySearcher search = new DirectorySearcher(entry);

                search.Filter = "(userPrincipalName=" + userPrincipalName + ")";
                search.PropertiesToLoad.Add("cn");
                search.PropertiesToLoad.Add("wWWHomePage");
                search.PropertiesToLoad.Add("mail");
                search.PropertiesToLoad.Add("SAMAccountName");
                search.PropertiesToLoad.Add("targetAddress");
                search.PropertiesToLoad.Add("mailNickname");
                search.PropertiesToLoad.Add("proxyAddresses");
                search.PropertiesToLoad.Add("displayName");
                SearchResult result = search.FindOne();

                if (result == null)
                    return false;

                string domainAndUsername    = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
                DirectoryEntry en           = new DirectoryEntry(result.Path, domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);
                en.Properties["mail"].Value = entity.mail;

                if (entity.description.Length > 65)
                    en.Properties["Description"].Value = entity.description.Substring(0, 65).Trim();
                else
                    en.Properties["Description"].Value = entity.description.Trim();

                en.Properties["targetAddress"].Value        = "SMTP:" + en.Properties["mail"].Value;
                en.Properties["mailNickname"].Value         = en.Properties["samAccountName"].Value + "IAE";
                en.Properties["proxyAddresses"].Value       = "SMTP:" + en.Properties["mail"].Value;
                en.Properties["userPrincipalName"].Value = entity.userPrincipalName.Trim();
                en.Properties["userAccountControl"].Value   = entity.userAccountControl;
                en.Properties["extensionAttribute2"].Value = entity.extensionAttribute2.Trim();
                en.Properties["wWWHomePage"].Value = entity.WWWHomePage;

                en.CommitChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo actualizar el usuario en el AD.  -> " + ex.Message);
            }

            return true;
        }

        /// <summary>
        /// Agrega un usuario en el AD
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="ous"></param>
        public void AgregarUsuario(SecurityEntity entity, string[] ous)
        {
            CargarAtributosUsuarioAD(entity, ous);
        }

        /// <summary>
        /// Agrega un usuario en el AD
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="ous"></param>
        public bool CargarAtributosUsuarioAD(SecurityEntity entity, string[] ous)
        {
                //Ejemplo:
                //entry = entry.Children.Find("OU=IAE");
                //entry = entry.Children.Find("OU=ALUMNI");
                //entry = entry.Children.Find("OU=USERS");
                //entry = entry.Children.Find("OU=MBA");
                //entry = entry.Children.Find("OU=2017");

                DirectoryEntry de = getDirectoryEntry();

                if (ous.Count() <= 0)
                    return false;

                foreach (string ou in ous)
                    de = de.Children.Find("OU=" + HelperString.EliminarCaracteresEspeciales(ou));

                DirectorySearcher deSearch = new DirectorySearcher(de);
                deSearch.Filter = "(&(objectClass=user) (cn=" + entity.cn + "))";

                SearchResult result = deSearch.FindOne();

                //En el caso que exita en la misma OU, se llama nuevamente 
                //con el CN igual que el username.
                if (result != null)
                {
                    entity.cn = entity.cn1;
                }

                // Use the Add method to add a user to an organizational unit.
                DirectoryEntry usr = de.Children.Add("CN=" + entity.cn, "user");

                //Valido datos completos
                if (string.IsNullOrEmpty(entity.SAMAccountName))
                    throw new Exception("No se pudo agregar el usuario. El atributo SAMAccountName no puede ser nulo o vacío.");
                if (string.IsNullOrEmpty(entity.givenName))
                    throw new Exception("No se pudo agregar el usuario. El atributo givenName no puede ser nulo o vacío.");
                if (string.IsNullOrEmpty(entity.sn))
                    throw new Exception("No se pudo agregar el usuario. El atributo sn no puede ser nulo o vacío.");
                if (string.IsNullOrEmpty(entity.mail))
                    throw new Exception("No se pudo agregar el usuario. El atributo mail no puede ser nulo o vacío.");

                if (entity.SAMAccountName.Length > 20)
                    usr.Properties["samAccountName"].Value = entity.SAMAccountName.Substring(0, 20).Trim();
                else
                    usr.Properties["samAccountName"].Value = entity.SAMAccountName.Trim();

                if (entity.description.Length > 65)
                    usr.Properties["Description"].Value = entity.description.Substring(0, 65).Trim();
                else
                    usr.Properties["Description"].Value = entity.description.Trim();

                usr.Properties["givenName"].Value = entity.givenName.Trim();
                usr.Properties["sn"].Value = entity.sn.Trim();
                usr.Properties["mail"].Value = entity.mail.Trim();
                usr.Properties["WWWHomePage"].Value = entity.WWWHomePage.Trim();
                usr.Properties["userPrincipalName"].Value = entity.userPrincipalName.Trim();
                usr.Properties["targetAddress"].Value = "SMTP:" + usr.Properties["mail"].Value;
                usr.Properties["mailNickname"].Value = usr.Properties["samAccountName"].Value + "IAE";
                usr.Properties["proxyAddresses"].Value = "SMTP:" + usr.Properties["mail"].Value;
                usr.Properties["displayName"].Value = entity.displayName.Trim();
                usr.Properties["extensionAttribute2"].Value = entity.extensionAttribute2.Trim();
            
                usr.CommitChanges();

                usr.Invoke("setpassword", entity.userPassword);
                int i;
                int.TryParse(entity.userAccountControl, out i);
                if (i > 0)
                    usr.Properties["userAccountControl"].Value = i;

                usr.CommitChanges();

                return true;
        }

        /// <summary>
        /// Agrega grupo a usuario en el AD
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="grupo"></param>
        public bool AgregarUsuarioEnGrupo(string userPrincipalName, string grupo)
        {
            try
            {
                grupo = HelperString.EliminarCaracteresEspeciales(grupo);
                string domainAndUsername = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
                DirectoryEntry de = new DirectoryEntry(ConfigurationSettings.AppSettings["LDAP_PATH"], domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

                DirectorySearcher deSearch2 = new DirectorySearcher(de);
                deSearch2.Filter = "(userPrincipalName=" + userPrincipalName + ")";

                SearchResult results2 = deSearch2.FindOne();

                DirectoryEntry deUser = new DirectoryEntry(results2.Path, domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

                DirectorySearcher deSearch = new DirectorySearcher(de);

                deSearch.Filter = "(&(objectClass=group) (cn=" + grupo + "))";
                deSearch.PropertiesToLoad.Add("cn");
                deSearch.PropertiesToLoad.Add("member");

                SearchResult result = deSearch.FindOne();

                if (result != null)
                {
                    DirectoryEntry group = new DirectoryEntry(result.Path, domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

                    group.Properties["member"].Add(deUser.Properties["distinguishedName"].Value);
                    group.CommitChanges();

                    group.Close();
                }

            }
            catch (System.DirectoryServices.DirectoryServicesCOMException ex)
            {
                throw new Exception("No se pudo agregar el usuario al grupo " + grupo + " al AD. ->  " + ex.Message);
            }

            return true;
        }

        /// <summary>
        /// Agrega grupo a grupo en el AD
        /// </summary>
        /// <param name="grupo"></param>
        /// <param name="grupoadd"></param>
        public bool AgregaGrupoEnGrupo(string grupo, string grupoadd)
        {
            try
            {
                string domainAndUsername = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
                DirectoryEntry de = new DirectoryEntry(ConfigurationSettings.AppSettings["LDAP_PATH"], domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

                DirectorySearcher deSearch2 = new DirectorySearcher(de);
                deSearch2.Filter            = "(&(objectClass=group) (cn=" + grupo + "))";

                SearchResult results2       = deSearch2.FindOne();

                DirectoryEntry deUser = new DirectoryEntry(results2.Path, domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

                DirectorySearcher deSearch = new DirectorySearcher(de);

                deSearch.Filter = "(&(objectClass=group) (cn=" + grupoadd + "))";
                deSearch.PropertiesToLoad.Add("cn");
                deSearch.PropertiesToLoad.Add("member");

                SearchResult result = deSearch.FindOne();

                if (result != null)
                {
                    DirectoryEntry group = new DirectoryEntry(result.Path, domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

                    group.Properties["member"].Add(deUser.Properties["distinguishedName"].Value);
                    group.CommitChanges();

                    group.Close();
                }
            }
            catch (System.DirectoryServices.DirectoryServicesCOMException ex)
            {
                throw new Exception("No se pudo agregar el usuario al grupo " + grupo + " al AD. ->  " + ex.Message);
            }

            return true;
        }

        /// <summary>
        /// Crea una unidad de organizacion
        /// </summary>
        /// <param name="ous"></param>
        public bool CrearOrganizationUnit(string[] ous)
        {
            string organizationUnit = string.Empty;
            try
            {
                DirectoryEntry de = getDirectoryEntry();

                if (ous.Count() <= 0)
                    return false;

                //Ejemplo:
                //entry = entry.Children.Find("OU=IAE");
                //entry = entry.Children.Find("OU=ALUMNI");
                //entry = entry.Children.Find("OU=USERS");
                //entry = entry.Children.Find("OU=2955-MBA 2017");
                //entry = entry.Children.Find("OU=2017");

                int cont = 1;
                foreach (string ou in ous)
                {
                    if (ous.Count() == cont)
                    {
                        organizationUnit = HelperString.EliminarCaracteresEspeciales(ou);
                        break;
                    }

                    de = de.Children.Add("OU=" + HelperString.EliminarCaracteresEspeciales(ou), "OrganizationalUnit");

                    if (!DirectoryEntry.Exists(de.Path))
                        de.CommitChanges();

                    cont++;
                }
                
                // Use the Add method to add a user to an organizational unit.
                de = de.Children.Add("OU=" + organizationUnit, "OrganizationalUnit");

                if (DirectoryEntry.Exists(de.Path))
                    return true;

                de.CommitChanges();
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("The object already exists"))
                    return true;

                throw new Exception("No se pudo agregar las OrganizationalUnits al AD. " + organizationUnit + "  -> " + ex.Message);
            }

            return true;
        }

        /// <summary>
        /// Mueve usuario de OU
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="tipoDni"></param>
        /// <param name="dni"></param>
        /// <param name="ous"></param>
        /// <param name="mail"></param>
        public bool MoverUsuarioOU(string userPrincipalName, string tipoDni, string dni, string[] ous, string mail)
        {
            string organizationUnit = string.Empty;
            try
            {
                DirectoryEntry entry = getDirectoryEntry();

                if (ous.Count() <= 0)
                    return false;

                //Ejemplo:
                //entry = entry.Children.Find("OU=IAE");
                //entry = entry.Children.Find("OU=ALUMNI");
                //entry = entry.Children.Find("OU=USERS");
                //entry = entry.Children.Find("OU=2955-MBA 2017");
                //entry = entry.Children.Find("OU=2017");
                
                int cont = 1;
                foreach (string ou in ous)
                {
                    if (ous.Count() == cont)
                    {
                        organizationUnit = HelperString.EliminarCaracteresEspeciales(ou);
                        break;
                    }

                    entry = entry.Children.Find("OU=" + HelperString.EliminarCaracteresEspeciales(ou));
                    cont++;
                }

                entry = entry.Children.Find("OU=" + organizationUnit);

                DirectoryEntry eLocation = GetDirectoryEntryUsuario(userPrincipalName, tipoDni, dni, mail);

                if (eLocation == null)
                    return false;

                DirectoryEntry nLocation = entry;
                eLocation.MoveTo(nLocation);
                nLocation.Close();
                eLocation.Close();

            }
            catch (Exception ex)
            {
                throw new Exception("No se pudo mover el usuario a la OU. " + organizationUnit + "  -> " + ex.Message);
            }

            return true;
        }

        /// <summary>
        /// Obtiene el Directory ENtry segun usuario pasado como parametro
        /// </summary>
        /// <param name="userPrincipalName"></param>
        /// <param name="tipoDni"></param>
        /// <param name="dni"></param>
        /// <param name="mail"></param>
        public DirectoryEntry GetDirectoryEntryUsuario(string userPrincipalName, string tipoDni, string dni, string mail)
        {
            string domainAndUsername = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
            DirectoryEntry entry = new DirectoryEntry(ConfigurationSettings.AppSettings["LDAP_PATH"], domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

            string path = string.Empty;
            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(userPrincipalName=" + userPrincipalName + ")";
            search.PropertiesToLoad.Add("cn");
            search.PropertiesToLoad.Add("wWWHomePage");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return new DirectoryEntry();

            foreach (SearchResult result in results) 
            {
                if (null == result)
                    continue;

                if (result.Properties["wWWHomePage"].Count > 0)
                {
                    wWWHomePage = result.Properties["wWWHomePage"][0].ToString();
                    string[] arrDni = wWWHomePage.Split('#');

                    if (arrDni[0] == tipoDni && arrDni[1] == dni)
                        path = result.Path;
                }
                if (string.IsNullOrEmpty(path))
                {
                    search.Filter = "(mail=" + mail + ")";
                    search.PropertiesToLoad.Add("userPrincipalName");
                    SearchResult result2 = search.FindOne();

                    if (result2 != null)
                        path = result2.Path;

                }
                if (string.IsNullOrEmpty(path))
                {
                    search.Filter = "(extensionAttribute2=" + mail + ")";
                    search.PropertiesToLoad.Add("userPrincipalName");
                    SearchResult results3 = search.FindOne();
                        
                    if (results3 != null)
                        path = result.Path;
                }
            }
                
            return new DirectoryEntry(path, domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);
        }

        /// <summary>
        /// Retorna el mail del usuario del ad
        /// </summary>
        /// <param name="userPrincipalName"></param>
        ///  <param name="tipoDni"></param>
        ///  <param name="dni"></param>
        public string GetUsuarioMail(string userPrincipalName, string tipoDni, string dni)
        {
            DirectoryEntry entry = getDirectoryEntry();
            
            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(userPrincipalName=" + userPrincipalName + ")";
            search.PropertiesToLoad.Add("mail");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return string.Empty;

            foreach (SearchResult result in results)
            {
                if (null == result)
                    continue;

                if (result.Properties["mail"].Count > 0)
                    return result.Properties["mail"][0].ToString();
            }

            return string.Empty;
        }
        
        /// <summary>
        /// Retorna el mail del usuario del ad
        /// </summary>
        /// <param name="userName"></param>
        public string GetUsuarioPrincipalName(string userName)
        {
            DirectoryEntry entry = getDirectoryEntry();

            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(SAMAccountName=" + userName + ")";
            search.PropertiesToLoad.Add("userPrincipalName");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return string.Empty;

            foreach (SearchResult result in results)
            {
                if (null == result)
                    continue;

                if (result.Properties["userPrincipalName"].Count > 0)
                    return result.Properties["userPrincipalName"][0].ToString();
            }

            return string.Empty;
        }

        /// <summary>
        /// Retorna el mail del usuario del ad
        /// </summary>
        /// <param name="userPrincipalName"></param>
        public string GetCompany(string userPrincipalName)
        {
            DirectoryEntry entry = getDirectoryEntry();
            
            string wWWHomePage = string.Empty;
            //Bind to the native AdsObject to force authentication.
            object obj = entry.NativeObject;

            DirectorySearcher search = new DirectorySearcher(entry);

            search.Filter = "(userPrincipalName=" + userPrincipalName + ")";
            search.PropertiesToLoad.Add("company");
            SearchResultCollection results = search.FindAll();

            if (results.Count <= 0)
                return string.Empty;

            foreach (SearchResult result in results)
            {
                if (null == result)
                    continue;
                    
                if (result.Properties["company"].Count > 0)
                    return result.Properties["company"][0].ToString();
            }

            return string.Empty;
        }

        #endregion < Metodos Privados >
    }
}
