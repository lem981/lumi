using Lumini.BusinessEntities;
using Lumini.BusinessEntities.Envios;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Actualizar_GDC.LogManager;

namespace ActualizarMaterialAcademicoIESE
{
    internal class Program
    {
        static string _valorUltimoError = string.Empty;
        static DateTime _ultimoLog = new DateTime();
        private static EntityAdapter<MaterialAcademico> _adapter = new EntityAdapter<MaterialAcademico>();
        private static PropertyMappingCollection _mappings = InitMappings();

        static void Main(string[] args)
        {
            Console.WriteLine("The program has started");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            List<MaterialAcademico> materialesAcademicos = GetListMaterialAcademicosIESE();
            ShowLogginInformation(materialesAcademicos);
            loggearMaterialesAcademicoIESE(materialesAcademicos);
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            Console.WriteLine("Material IESE files are moving to the Backup folder");
            CleanTheFolder(materialesAcademicos);
            Console.WriteLine("The program has finished");
        }
        public static void ShowLogginInformation(List<MaterialAcademico> materialesAcademicos)
        {
            Console.WriteLine("Logging IESE information...");
            Console.WriteLine("\n");
            foreach (var material in materialesAcademicos)
            {
                Console.WriteLine($"Logging {material.Id} in MaterialAcademicoCasoIESE");
                Console.WriteLine($"Logging {material.IdOrigen} in MaterialAcademicoCasoIESE");
                Console.WriteLine($"Logging {material.IdTipoMaterial} in MaterialAcademicoCasoIESE");
                Console.WriteLine("\n");
            }
        }
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("NumeroMaterial", "NumeroMaterial");
            mappings.Add("Version", "Version");
            mappings.Add("Codigo", "Codigo");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("Abstract", "Abstract");
            mappings.Add("ISBN", "ISBN");
            mappings.Add("EmpresaProtagonista", "EmpresaProtagonista");
            mappings.Add("LinkRelacionado", "LinkRelacionado");
            mappings.Add("NroPaginas", "NroPaginas");
            mappings.Add("TiempoProcesoPublicacion", "TiempoProcesoPublicacion");
            mappings.Add("Alfabetizacion", "Alfabetizacion");
            mappings.Add("Documento", "Documento");
            mappings.Add("DocumentoPersistente", "Documento");
            mappings.Add("DocumentoPDF", "DocumentoPDF");
            mappings.Add("FechaCambioEstado", "FechaCambioEstado");
            mappings.Add("FechaCatalogacionCopyright", "FechaCatalogacionCopyright");
            mappings.Add("FechaCreacion", "FechaCreacion");
            mappings.Add("FechaEscritura", "FechaEscritura");
            mappings.Add("FechaImpresionACES", "FechaImpresionACES");
            mappings.Add("FechaOcurrencia", "FechaOcurrencia");
            mappings.Add("FechaRevisionActualizacion", "FechaRevisionActualizacion");
            mappings.Add("FechaUltimaModificacion", "FechaUltimaModificacion");
            mappings.Add("IdCantidadEmpleados", "Id_CantidadEmpleados");
            mappings.Add("IdCiudad", "Id_Ciudad");
            mappings.Add("IdEstado", "Id_Estado");
            mappings.Add("IdFacturacionAnual", "Id_FacturacionAnual");
            mappings.Add("IdFuenteContexto", "Id_FuenteContexto");
            mappings.Add("IdIdioma", "Id_Idioma");
            mappings.Add("IdIndustria", "Id_Industria");
            mappings.Add("IdOrigen", "Id_Origen");
            mappings.Add("IdPais", "Id_Pais");
            mappings.Add("IdPersonaCreacion", "Id_Persona_Creacion");
            mappings.Add("IdPersonaUltimaModificacion", "Id_Persona_UltimaModificacion");
            mappings.Add("IdRegion", "Id_Region");
            mappings.Add("IdTipoMaterial", "Id_TipoMaterial");
            mappings.Add("IdTipoTituloAplicacion", "Id_TipoTituloAplicacion");
            mappings.Add("Activo", "Activo");
            mappings.Add("AutorizacionEmpresaPI", "AutorizacionEmpresaPI");
            mappings.Add("AutorizacionEmpresaProfesor", "AutorizacionEmpresaProfesor");
            mappings.Add("AutorizacionUsoPI", "AutorizacionUsoPI");
            mappings.Add("AutorizacionUsoProf", "AutorizacionUsoProf");
            mappings.Add("MaterialProvisorio", "MaterialProvisorio");
            mappings.Add("ResguardoObra", "ResguardoObra");
            mappings.Add("ResguardoTitulo", "ResguardoTitulo");
            mappings.Add("TieneConvenio", "TieneConvenio");
            mappings.Add("Ts", "ts");
            mappings.Add("Catalogacion", "Catalogacion");
            mappings.Add("FechaVto", "FechaVto");
            mappings.Add("SincronismoOk", "SincronismoOk");
            mappings.Add("Observaciones", "Observaciones");
            mappings.Add("PaginaDesde", "PaginaDesde");
            mappings.Add("PaginaHasta", "PaginaHasta");
            mappings.Add("DocumentoNombre", "DocumentoNombre");
            mappings.Add("DocumentoExtension", "DocumentoExtension");
            mappings.Add("DocumentoFechaUpload", "DocumentoFechaUpload");
            mappings.Add("DocumentoTamano", "DocumentoTamano");
            mappings.Add("Id_Persona_Upload", "Id_Persona_Upload");
            mappings.Add("IsVersionAnterior", "VersionAnterior");
            mappings.Add("RegeneraDoc", "RegeneraDoc");
            mappings.Add("Foto", "Foto");
            mappings.Add("FotoExtension", "FotoExtension");
            mappings.Add("URL", "URL");
            mappings.Add("IsDestacado", "IsDestacado");
            mappings.Add("IsNovedad", "IsNovedad");
            mappings.Add("ExcluirNovedad", "ExcluirNovedad");
            mappings.Add("FechaLlegadaPubManual", "FechaLlegadaPubManual");
            mappings.Add("FechaLlegadaRegManual", "FechaLlegadaRegManual");
            mappings.Add("Comercializable", "Comercializable");
            return mappings;
        }

        public static void MoveTheFile(string fileName, MaterialAcademico materialAcademico)
        {

            string configValueOrigen = ConfigurationManager.AppSettings["MATERIAL_ORIGEN_IESE"];
            string configValueBackupIESE = ConfigurationManager.AppSettings["MATERIAL_IESE_BACKUP"];
            string path = configValueOrigen + fileName;
            string path2 = configValueBackupIESE + fileName;

            try
            {
                if (File.Exists(path))
                {
                    string directoryPath = Path.GetDirectoryName(path2);
                    if (!Directory.Exists(directoryPath))
                    {
                        Directory.CreateDirectory(directoryPath);
                    }
                    File.Move(path, path2);
                }
                else
                {
                    throw new Exception();
                }
            }
            catch (Exception e)
            {
                string errorMessage = "An error occurred while moving the file: " + e.Message;
                Console.WriteLine(errorMessage);
                throw new Exception(errorMessage, e);
            }

        }


        static string GetConfigValue(ConfiguracionKey value)
        {
            return ConfigurationManager.AppSettings[value.ToString()];
        }

        static void loggearMaterialesAcademicoIESE(List<MaterialAcademico> materiales)
        {
            try
            {
                _valorUltimoError = "Logging Material Academico IESE";
                _ultimoLog = DateTime.Now;

                string LOG_PATH = ConfigurationManager.AppSettings["LOG_PATH_MATERIALIESE"];
                if (File.Exists(LOG_PATH))
                {
                    using (StreamWriter _writerFile = new StreamWriter(LOG_PATH, true))
                    {
                        foreach (var material in materiales)
                        {
                            string message = $"[Fecha Hora:{DateTime.Now}]\n";
                            message += $"Id: {material.Id}\n";
                            message += $"NumeroMaterial: {material.NumeroMaterial}\n";
                            message += $"Version: {material.Version}\n";
                            message += $"Origen: {material.IdOrigen}\n";
                            message += $"Id Tipo Material: {material.IdTipoMaterial}\n";
                            message += $"Titulo {material.Titulo}\n";
                            _writerFile.WriteLine(message);
                        }
                    }
                }
                else
                {
                    using (StreamWriter _sr = new StreamWriter(LOG_PATH))
                    {
                        foreach (var material in materiales)
                        {
                            string message = $"[Fecha Hora:{DateTime.Now}]\n";
                            message += $"Id: {material.Id}\n";
                            message += $"NumeroMaterial: {material.NumeroMaterial}\n";
                            message += $"Version: {material.Version}\n";
                            message += $"Origen: {material.IdOrigen}\n";
                            message += $"Id Tipo Material: {material.IdTipoMaterial}\n";
                            message += $"Titulo {material.Titulo}\n";
                            _sr.WriteLine(message);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

        }

        public static void CleanTheFolder(List<MaterialAcademico> materialAcademicos)
        {
            try
            {
                string folderPath = ConfigurationManager.AppSettings["LOG_PATH_MATERIALIESE"];

                if (Directory.Exists(folderPath))
                {
                    string[] files = Directory.GetFiles(folderPath);

                    foreach (string file in files)
                    {
                        string[] partsOfFile = file.Split('\\');
                        string[] numberOfMaterial = partsOfFile[3].Split('.');
                        MaterialAcademico result = CheckExistsInMaterialIESE(materialAcademicos, numberOfMaterial[0]);
                        if (result != null)
                        {
                            MoveTheFile(partsOfFile[3], result);
                        }
                    }

                    SavePDFMaterialAcademicoDefault();
                }
                else
                {
                    throw new Exception();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("The process failed: {0}", e.ToString());
            }

        }

        public static MaterialAcademico CheckExistsInMaterialIESE(List<MaterialAcademico> materialAcademicos, string numberOfMaterial)
        {
            try
            {
                var result = materialAcademicos.Find(material => material.Id.ToString() == numberOfMaterial);
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine("The process failed: {0}", e.ToString());
                throw;
            }
        }
        public static List<MaterialAcademico> GetListMaterialAcademicosIESE()
        {
            try
            {
                List<MaterialAcademico> materialAcademicos;
                Database database = DatabaseFactory.CreateDatabase();
                using (IDataReader reader = database.ExecuteReader("MaterialAcademicoIESE_sp"))
                {
                    materialAcademicos = (List<MaterialAcademico>)_adapter.Execute(reader, _mappings);
                }
                return materialAcademicos;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                throw;
            }


        }

        static void SavePDFMaterialAcademicoDefault()
        {
            try
            {
                string filePath = ConfigurationManager.AppSettings["MATERIAL_IESE_DEFAULT"];
                object objectMaterial = null;
                using (var fileDoc = new FileStream(filePath.ToString(), FileMode.Open, FileAccess.ReadWrite))
                {
                    var buffer = new byte[fileDoc.Length];
                    fileDoc.Read(buffer, 0, (buffer.Length));
                    fileDoc.Close();
                    objectMaterial = buffer;
                }
                Database database = DatabaseFactory.CreateDatabase();
                database.ExecuteReader("MaterialAcademicoIESEUpdate_sp", objectMaterial);
            }
            catch (Exception e)
            {
                throw new Exception();
            }

        }
    }
}
