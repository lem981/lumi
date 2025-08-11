using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Security;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.Log;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Common;

namespace Lumini.ImportacionMA
{
    public partial class frmImportacionMA : Form
    {

        private const string CONNECTION_STRING = "Database=Lumini_DB;Server=10.80.10.98;User Id=User_Lumini;Password=486mmul15!";
        private const string LOG_PATH = "C:\\temp\\Lumini_Log_Importacion";

        private string NombreArchivo = string.Empty;

        public frmImportacionMA()
        {
            InitializeComponent();
        }

        private void btnExplorar_Click(object sender, EventArgs e)
        {
            try
            {
                ExplorarDirectorio();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnProcesar_Click(object sender, EventArgs e)
        {
            try
            {
                Procesar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void ExplorarDirectorio()
        {
            fbdExplorar.ShowDialog();
            txtDirectorio.Text = fbdExplorar.SelectedPath;
        }

        void Procesar() {
            Validaciones();

            SqlConnection miConexion = new SqlConnection();
            miConexion.ConnectionString = CONNECTION_STRING;
            miConexion.Open();
            SqlTransaction miTransaccion;
            miTransaccion = miConexion.BeginTransaction();
            bool huboError = false;
            NombreArchivo = string.Empty;

            try
            {
                // Para cada archivo, me fijo si el tipo es valido
                foreach (string fileName in Directory.GetFiles(txtDirectorio.Text))
                {
                    string[] valoresNombre = fileName.Split('.');
                    if (valoresNombre.Length == 2)
                    {
                        string extension = valoresNombre[1];
                        string[] valoresDirectorio = valoresNombre[0].Split('\\');
                        string nombre = valoresDirectorio[valoresDirectorio.Length - 1];
                        if (TipoArchivoEsValido(extension))
                        {

                            // Aca obtengo los bytes
                            FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                            byte[] bytes = new byte[fs.Length];
                            fs.Read(bytes, 0, bytes.Length);
                            fs.Close();
                            // ---------------------------------

                            // Acá actualizo el material
                            if (ActualizarMaterial(nombre, bytes, TipoContenido(extension), extension, miConexion, miTransaccion) == 0)
                            {
                                //throw new Exception("No se encuentra el documento con el UNID de Casoteca indicado: " + fileName);
                                huboError = true;
                                string error = String.Format("No se encuentra el material con UNID Casoteca igual a '{0}'", nombre);
                                LogError(error);
                            }
                        }
                    }
                }
                if(huboError)
                    throw new Exception(String.Format("El proceso se ha cancelado. Consultar el log en {0}.",LOG_PATH));
                miTransaccion.Commit();
                MessageBox.Show("El proceso finalizó correctamente.");
            }
            catch (Exception ex)
            {
                miTransaccion.Rollback();
                throw ex;
            }
            finally
            {                
                miConexion.Close();
            }
        }

        void Validaciones() {
            if (txtDirectorio.Text == string.Empty)
                throw new Exception("Debe ingresar el directorio de entrada.");
            if (!Directory.Exists(txtDirectorio.Text))
                throw new Exception("El directorio de entrada no existe.");
        }

        bool TipoArchivoEsValido(string extension) {
            bool esValido = false
                || extension == "doc"
                || extension == "docx"
                || extension == "pdf"
                || extension == "xls"
                || extension == "xlsx"
                || extension == "ppt"
                ;
            
            return esValido;
        }

        string TipoContenido(string extension) {
            string tipoContenido = string.Empty;
            switch (extension) {
                case "doc":
                    tipoContenido = "application/msword";
                    break;
                case "docx":
                    tipoContenido = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    break;
                case "pdf":
                    tipoContenido = "application/pdf";
                    break;
                case "xls":
                    tipoContenido = "application/msexcel";
                    break;
                case "xlsx":
                    tipoContenido = "application/msexcel";
                    break;
                case "ppt":
                    tipoContenido = "application/vnd.ms-powerpoint";
                    break;
            }
            return tipoContenido;
        }

        int ActualizarMaterial(string nombreArchivo, byte[] documento, string tipoContenido, string tipoArchivo, SqlConnection conexion, SqlTransaction transaccion)
        {
            SqlCommand _sqlCommand = new SqlCommand();
            _sqlCommand.Connection = conexion;
            _sqlCommand.CommandTimeout = 320;

            try
            {
                SqlParameter[] _sqlParam = new SqlParameter[4];
                _sqlParam[0] = new SqlParameter("@vaNombreArchivo", SqlDbType.VarChar, 500);
                _sqlParam[1] = new SqlParameter("@vbDocumento", SqlDbType.VarBinary);
                _sqlParam[2] = new SqlParameter("@nvContentType", SqlDbType.VarChar, 200);
                _sqlParam[3] = new SqlParameter("@vaTipoArchivo", SqlDbType.VarChar, 10);

                _sqlParam[0].Value = nombreArchivo;
                _sqlParam[1].Value = documento;
                _sqlParam[2].Value = tipoContenido;
                _sqlParam[3].Value = tipoArchivo;

                _sqlCommand.CommandType = CommandType.StoredProcedure;
                _sqlCommand.CommandText = "MaterialAcademico_Casoteca_Upd_sp";
                _sqlCommand.Parameters.AddRange(_sqlParam);
                _sqlCommand.Transaction = transaccion;
                                
                return _sqlCommand.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        void LogError(string error) {

            if (NombreArchivo == string.Empty)
            {
                NombreArchivo = LOG_PATH;
                NombreArchivo += DateTime.Now.Year.ToString();
                if (DateTime.Now.Month < 10)
                    NombreArchivo += "0";
                NombreArchivo += DateTime.Now.Month.ToString();
                if (DateTime.Now.Day < 10)
                    NombreArchivo += "0";
                NombreArchivo += DateTime.Now.Day.ToString();
                if (DateTime.Now.Hour < 10)
                    NombreArchivo += "0";
                NombreArchivo += DateTime.Now.Hour.ToString();
                if (DateTime.Now.Minute < 10)
                    NombreArchivo += "0";
                NombreArchivo += DateTime.Now.Minute.ToString();
                if (DateTime.Now.Second < 10)
                    NombreArchivo += "0";
                NombreArchivo += DateTime.Now.Second.ToString();
                NombreArchivo += ".txt";
            }
            StreamWriter _writerFile = new StreamWriter(NombreArchivo, true);
            _writerFile.WriteLine(error);
            _writerFile.Close();
        }
    }
}
