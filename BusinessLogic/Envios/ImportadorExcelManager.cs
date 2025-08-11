using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Configuration;
using System.Web.UI.WebControls;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Data;
using System.DirectoryServices;
using Lumini.BusinessLogic.EnviosDRM;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.Security;

namespace Lumini.BusinessLogic.Envios
{
    public class ImportadorExcelManager
    {

        
        private UsuarioManager _usuarioManager = new UsuarioManager();
        private DestinatarioManager _destinatarioManager = new DestinatarioManager();
        private DestinatarioDRMManager _destinatarioDRMManager = new DestinatarioDRMManager();
        /// <summary>
        /// Retorno el listado de usuario generados desde el excel
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public List<Destinatario> GetUsuariosByExcel(string filename)
        {
            List<Destinatario> destinatarios = new List<Destinatario>();
            DataTable documentoXLS = new ImportadorExcelDataAccess().GetDocumentoXLS(filename);

            foreach (DataRow _row in documentoXLS.Rows)
            {
                if ((_row["Nombre"].ToString().ToLower() != "material" && _row["Apellido"].ToString().ToLower() != "académico")
                   && (_row["Nombre"].ToString().Trim(' ') != "" && _row["Apellido"].ToString().Trim(' ') != ""))
                {
                    Destinatario destinatario = new Destinatario();

                    destinatario.Nombre = _row["Nombre"].ToString().Trim();
                    if (_row["SegundoNombre"] != null)
                        destinatario.SegundoNombre = _row["SegundoNombre"].ToString().Trim();
                    destinatario.Apellido = _row["Apellido"].ToString().Trim();
                    string tipoDocumento = _row["TipoDocumento"].ToString().Trim();
                    string documento = _row["Documento"].ToString().Trim().Replace(",", "").Replace(";", "").Replace(".", "");

                    new ReflectionManager().setId(destinatario, "Documento", documento);
                    new ReflectionManager().setId(destinatario, "TipoDocumento", tipoDocumento);

                    destinatario.EMail = _row["Email"].ToString().Trim(); 
                    destinatario.Password = Common.Encryptation.Encrypt(SecurityManager.GenerarPassword(destinatario.Nombre, destinatario.Documento));
                    _destinatarioManager.SetADUserPrincipalName(destinatario);
                    _destinatarioManager.CredencialesGuardadas(destinatario);
                    destinatario.EmailVerificado = _usuarioManager.VerificarMail(destinatario.EMail);


                    string activo = _row["Activo"].ToString().ToLower().Trim();
                    destinatario.Activo = activo.Equals("si");

                    string excluido = _row["Excluído"].ToString().ToLower().Trim();
                    destinatario.Excluido = excluido.Equals("si");

                    destinatario.Equipo = _row["Equipo"].ToString().Trim();

                    destinatario.EsOrigenCRM = false;
                    destinatario.enviado = false;
                    
                    destinatarios.Add(destinatario);
                }
            }

            return destinatarios;
        }



        /// <summary>
        /// Retorno el listado de usuario generados desde el excel
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public List<DestinatarioDRM> GetUsuariosDRMByExcel(string filename, List<DestinatarioDRM> destinatariosInDRM)
        {
            List<DestinatarioDRM> destinatarios = new List<DestinatarioDRM>();
            DataTable documentoXLS = new ImportadorExcelDataAccess().GetDocumentoXLS(filename);
  
            if (documentoXLS.Columns[0].ColumnName.ToLower() != "nombre")
                throw new Exception("La plantilla no posee el formato correcto. (Nombre, SegundoNombre, Apellido, Email, Activo)");
            if (documentoXLS.Columns[1].ColumnName.ToLower() != "segundonombre")
                throw new Exception("La plantilla no posee el formato correcto. (Nombre, SegundoNombre, Apellido, Email, Activo)");
            if (documentoXLS.Columns[2].ColumnName.ToLower() != "apellido")
                throw new Exception("La plantilla no posee el formato correcto. (Nombre, SegundoNombre, Apellido, Email, Activo)");
            if (documentoXLS.Columns[3].ColumnName.ToLower() != "email")
                throw new Exception("La plantilla no posee el formato correcto. (Nombre, SegundoNombre, Apellido, Email, Activo)");
            if (documentoXLS.Columns[4].ColumnName.ToLower() != "activo")
                throw new Exception("La plantilla no posee el formato correcto. (Nombre, SegundoNombre, Apellido, Email, Activo)");
            
            foreach (DataRow _row in documentoXLS.Rows)
            {
                if (_row["Nombre"].ToString() == String.Empty || _row["Apellido"].ToString() == String.Empty || _row["Email"].ToString() == String.Empty)
                    continue;

                if (_row["Nombre"].ToString().ToLower() != "material" && _row["Apellido"].ToString().ToLower() != "académico")
                {
                    DestinatarioDRM destinatario = new DestinatarioDRM();

                    destinatario.Usuario.Nombre = _row["Nombre"].ToString().Trim();
                    if (_row["SegundoNombre"] != null)
                        destinatario.Usuario.SegundoNombre = _row["SegundoNombre"].ToString().Trim();
                    destinatario.Usuario.Apellido = _row["Apellido"].ToString().Trim();

                    destinatario.Usuario.Email      = _row["Email"].ToString().Trim();
                    destinatario.Usuario.UserName   = _row["Email"].ToString().Trim();
                    destinatario.EmailVerificado    = _usuarioManager.VerificarMail(destinatario.Usuario.Email);

                    string activo           = _row["Activo"].ToString().ToLower().Trim();
                    destinatario.Activo     = activo.Equals("si");
                    destinatario.enviado    = false;

                    destinatarios.Add(destinatario);
                }
            }

            return destinatarios;
        }

        
 }

}


