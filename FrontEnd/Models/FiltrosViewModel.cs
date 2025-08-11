using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FrontEnd.Entities;
using FrontEnd.BusinessLogic.MaterialDigital_WS;
using System.Web.Script.Serialization;
using System.Configuration;
using System.DirectoryServices;

namespace FrontEnd.Models
{
    public class FiltrosViewModel
    {
        private MaterialDigitalSoapClient _service = new MaterialDigitalSoapClient();
        public string ProgramaId { get; set; }
        public string ModuloId { get; set; }
        public string MateriaId { get; set; }
        private BusinessLogic.LogManager _logManager = new BusinessLogic.LogManager();
        private string USUARIO_MATERIAL_ACADEMICO = System.Configuration.ConfigurationSettings.AppSettings["USUARIO_MATERIAL_ACADEMICO"].ToString().ToLower();

        public List<FilterWrapper> Programas { get; set; }

        public List<FilterWrapper> DropDownItems { get; set; }

        public FiltrosViewModel()
        {
            Programas = new List<FilterWrapper>();
        }

        public List<FilterWrapper> GetProgramasOrdenadosPorAnio(List<FilterWrapper> listaProgramas)
        {
            List<FilterWrapper> programasOrdenados = new List<FilterWrapper>();
            //pw = pw.GroupBy(x=>x.Id).Select(x=>x.First()).OrderBy(x=>x.Valor).ToList();
            foreach (FilterWrapper edicion in listaProgramas.GroupBy(x => x.Edicion).Select(x => x.First()).OrderBy(x => x.Edicion).ToList())
            {
                programasOrdenados.Add(new FilterWrapper() { Edicion = edicion.Edicion, Id = System.Convert.ToInt32(edicion.Edicion) * -1, Valor = edicion.Edicion });
                foreach (FilterWrapper programa in listaProgramas.Where(p => p.Edicion == edicion.Edicion).GroupBy(x => x.Id).Select(x => x.First()).OrderBy(x => x.Valor).ToList())
                {
                    programasOrdenados.Add(programa);
                }
            }

            return programasOrdenados;
        }

        public List<FilterWrapper> GetProgramas()
        {
            string user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]);
            string programas = String.Empty;

            if (user.ToLower() == USUARIO_MATERIAL_ACADEMICO)
            {
                programas = _service.GetProgramasEnCalidad(user);
            }
            else
            {
                programas = _service.GetProgramas(user);
            }

            List<FilterWrapper> pw = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(programas);
            pw = pw.GroupBy(x=>x.Id).Select(x=>x.First()).OrderBy(x=>x.Valor).ToList();
            return pw;
        }

        public List<FilterWrapper> GetModulos(int programaId)
        {

            var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]);
            string modulos = String.Empty;

            if (user.ToLower() == USUARIO_MATERIAL_ACADEMICO)
            {
                modulos = _service.GetModulosEnCalidad(user, programaId);
            }
            else
            {
                modulos = _service.GetModulos(user, programaId);
            }
            List<FilterWrapper> mw = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(modulos);
            return mw;
        }

        public List<FilterWrapper> GetMaterias(int programaId, int moduloId)
        {

            var user = GetUserPrincipalName(System.Web.HttpContext.Current.User.Identity.Name.Split('\\')[1]);
            string materias = String.Empty;

            if (user.ToLower() == USUARIO_MATERIAL_ACADEMICO)
            {
                materias = _service.GetMateriasEnCalidad(user, programaId, moduloId);
            }
            else
            {
                materias = _service.GetMaterias(user, programaId, moduloId);
            }

            List<FilterWrapper> mw = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(materias);
            return mw;
        }

        /// <summary>
        /// Retorna el userPrincipalName del usuario del ad
        /// </summary>
        /// <param name="userName"></param>
        public string  GetUserPrincipalName(string userName)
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

        private DirectoryEntry getDirectoryEntry()
        {
            string domainAndUsername = ConfigurationSettings.AppSettings["LADP_DOMAIN"] + @"\" + ConfigurationSettings.AppSettings["LADP_USER"];
            DirectoryEntry entry = new DirectoryEntry(ConfigurationSettings.AppSettings["LDAP_PATH"], domainAndUsername, ConfigurationSettings.AppSettings["LADP_PASS"]);

            return entry;
        }
    }
}