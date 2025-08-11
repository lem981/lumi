using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.IO;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using FrontEnd.Entities;
using System.Web;
using FrontEnd.BusinessLogic.BackendService;
using FrontEnd.BusinessLogic;
using System.Configuration;
using System.DirectoryServices;

namespace FrontEnd.BusinessLogic
{
    public class CryptographyManager
    {
        private BackendService.BackendServiceClient _service = new BackendService.BackendServiceClient();

        public void GenerarLinks(BloqueListaFrontEnd bloqueListaFrontEnd, int programaId, int moduloId, string nombreUsuario)
        {
            var fechaDiaPrograma = string.Empty;
            var bloquePorTurno = 0;
            var material = String.Empty;
            var fechaDescarga = DescargaManager.ConvertirCaracteresInvalidos(String.Format("{0:dd-MM-yyyy}", DateTime.Now));
            var usuario = GetUserPrincipalName(nombreUsuario.Split('\\')[1]);

            foreach (BloqueFrontEnd bloqueFrontEnd in bloqueListaFrontEnd.Bloques)
            {
                fechaDiaPrograma = DescargaManager.ConvertirCaracteresInvalidos(String.Format("{0:dd-MM-yyyy}", bloqueFrontEnd.Fecha));
                bloquePorTurno = bloqueFrontEnd.IdBloque;
                bloqueFrontEnd.Link = this.GetLinkBloque(bloqueFrontEnd, programaId);
                bloqueFrontEnd.LinkFecha = this.GetLinkBloquePorFecha(bloqueFrontEnd, programaId);
                string idsTodosLosMateriales = string.Empty;
                foreach (ActividadFrontEnd actividadFrontEnd in bloqueFrontEnd.Actividades)
                    foreach (MaterialFrontEnd materialFrontEnd in actividadFrontEnd.Materiales)
                    {
                        material = DescargaManager.ConvertirCaracteresInvalidos(materialFrontEnd.Codigo);
                        idsTodosLosMateriales += material + " ";
                        materialFrontEnd.Link = this.GetLinkMaterial(bloqueFrontEnd, programaId);
                    }

                var ids = new Collection<string>();

                foreach (var prof in bloqueFrontEnd.Profesores.Where(prof => ids.All(p => p != prof.IDurl)))
                    ids.Add(prof.IDurl);

                var urlsProfesores = new JavaScriptSerializer().Deserialize<ICollection<UrlProfesor>>(_service.ObtenerUrlsCvsProfesores(new JavaScriptSerializer().Serialize(ids)));

                foreach (var p in bloqueFrontEnd.Profesores)
                {
                    var url = urlsProfesores.FirstOrDefault(y => y.IdBackend == p.IDurl);
                    
                    p.UrlCVEs = url != null ? url.UrlEsp : string.Empty;
                    p.UrlCVEn = url != null ? url.UrlIng : string.Empty;
                }
            }
            int x = 0;
            if (bloqueListaFrontEnd.Bloques.Count > 0)
            {
                fechaDiaPrograma = DescargaManager.ConvertirCaracteresInvalidos(String.Format("{0:dd-MM-yyyy}", bloqueListaFrontEnd.Bloques[x].Fecha));
                x++;
                bloqueListaFrontEnd.Link = this.GetLinkEnvio(bloqueListaFrontEnd, programaId);
                bloqueListaFrontEnd.LinkMaterialExtracurricular = GetLinkMaterialExtracurricular(bloqueListaFrontEnd, programaId);
            }
        }

        private string GetLinkMaterialExtracurricular(BloqueListaFrontEnd bloqueListaFrontEnd, int programaId)
        {
            string parametros = bloqueListaFrontEnd.Bloques[0].IdEnvio + "|" + bloqueListaFrontEnd.Bloques[0].VersionCarpeta + "|" + programaId + "|" + DescargaManager.ConvertirCaracteresInvalidos(bloqueListaFrontEnd.MaterialExtracurricular);
            return parametros;
        }

        private string GetLinkMaterial(BloqueFrontEnd bloqueFrontEnd, int programaId)
        {
            string parametros = bloqueFrontEnd.IdEnvio + "|" + bloqueFrontEnd.VersionCarpeta + "|" + programaId;
            return parametros;
        }

        private string GetNombreArchivoBloque(BloqueFrontEnd bloque)
        {
            var tituloArchivo = bloque.Materia;
            return DescargaManager.ConvertirCaracteresInvalidos(tituloArchivo + " " + bloque.Fecha.ToString("dd-MM-yyyy") + " " + bloque.Horario);
        }


        private string GetLinkBloque(BloqueFrontEnd bloqueFrontEnd, int programaId)
        {
            string tituloArchivo = GetNombreArchivoBloque(bloqueFrontEnd);
            string parametros = bloqueFrontEnd.IdEnvio + "|" + bloqueFrontEnd.VersionCarpeta + "|" + programaId;
            return parametros;
        }


        private string GetLinkEnvio(BloqueListaFrontEnd bloqueListaFrontEnd, int programaId)
        {
            string parametros = bloqueListaFrontEnd.Bloques[0].IdEnvio.ToString() + "|" + bloqueListaFrontEnd.Bloques[0].VersionCarpeta + "|" + programaId;
            return parametros;
        }


        private string GetLinkBloquePorFecha(BloqueFrontEnd bloqueFrontEnd, int programaId)
        {
            string parametros = bloqueFrontEnd.IdEnvio + "|" + bloqueFrontEnd.VersionCarpeta + "|" + programaId;
            return parametros;
        }

        public string LeerToken(string key)
        {
            key = key.Replace('-', '/');
            System.Security.Cryptography.FromBase64Transform base64Transform = new FromBase64Transform(System.Security.Cryptography.FromBase64TransformMode.DoNotIgnoreWhiteSpaces);
            MemoryStream decryptedStream = new MemoryStream();

            CryptoStream cryptStream = new CryptoStream(decryptedStream, base64Transform, CryptoStreamMode.Write);

            byte[] dataBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(key);
            cryptStream.Write(dataBytes, 0, dataBytes.Length);
            cryptStream.FlushFinalBlock();
            decryptedStream.Position = 0;

            byte[] result = new byte[decryptedStream.Length];
            decryptedStream.Read(result, 0, Convert.ToInt32(decryptedStream.Length));
            cryptStream.Close();
            return Encoding.GetEncoding("ISO-8859-1").GetString(result);
        }

        public string EscribirToken(string key)
        {
            System.Security.Cryptography.ToBase64Transform base64Transform = new ToBase64Transform();
            MemoryStream decryptedStream = new MemoryStream();

            CryptoStream cryptStream = new CryptoStream(decryptedStream, base64Transform, CryptoStreamMode.Write);

            byte[] dataBytes = Encoding.GetEncoding("ISO-8859-1").GetBytes(key);
            cryptStream.Write(dataBytes, 0, dataBytes.Length);
            cryptStream.FlushFinalBlock();
            decryptedStream.Position = 0;

            byte[] result = new byte[decryptedStream.Length];
            decryptedStream.Read(result, 0, Convert.ToInt32(decryptedStream.Length));
            cryptStream.Close();
            return Encoding.GetEncoding("ISO-8859-1").GetString(result).Replace('/', '-');
        }

        private string generarURLCVprofesor(string idBackend, string culture)
        {
            
            return this._service.ObtenerUrlCvProfesor(idBackend, culture);
        }

        public string GetUserPrincipalName(string userName)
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
