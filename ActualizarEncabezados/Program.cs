using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Lumini.Interop;

namespace ActualizarEncabezados
{
    class Program
    {
        static string _idInProcess = string.Empty;
        static bool _isError = false;
        static int _idStart = 0;
        static int _idEnd = 0;
        static void Main(string[] args)
        {
            try
            {
                Console.Title = "Actualización de encabezado Documenetos IAE";
                Console.SetWindowSize(80, 25);
                _isError = false;                
                SetStartEnd();
                if (_isError)
                    return;

                UpdateHeader();
                if (!_idInProcess.Equals(string.Empty))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(string.Format("Los siguientes materiales no fueron actualizados:{0}", _idInProcess));
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Pulse una tecla cualquiera para salir.");
                    Console.Read();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(string.Format("El material {0} genero el siguiente error:{1}", _idInProcess, e.Message));
            }
            finally
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.CursorVisible = true;
                Console.Read();
            }
        }

        static void UpdateHeader()
        {
            DataTable _dt = GetAllMaterialesUpdate().Tables[0];
            int _rowsCount = _dt.Rows.Count;
            int _actualizados = 0;            
           
            //Escribo los labels
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.SetCursorPosition(0, 10);                        
            Console.WriteLine(string.Empty.PadRight(80, char.Parse("=")));
            Console.SetCursorPosition(0, 12);
            Console.WriteLine(string.Empty.PadRight(80, char.Parse("=")));
            Console.SetCursorPosition(0, 11);
            Console.WriteLine("Completado");
            Console.SetCursorPosition(16, 11);
            Console.WriteLine(string.Empty.PadRight(50,char.Parse("▒")));
            

            //Recorro los materiales
            foreach (DataRow row in _dt.Rows)
            {
                _actualizados++;
                int _pCompletado = (int)(((_actualizados ) / (decimal)_dt.Rows.Count) * 100);
                int progress = ((_pCompletado / 2) < 1) ? 1 : (_pCompletado / 2);
                
                Console.SetCursorPosition(0, 7);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine(string.Format("Procesando Documento id: {0}", row[0].ToString()));

                Console.SetCursorPosition(16, 11);
                Console.ForegroundColor = ConsoleColor.Blue; 
                string progressBar = string.Empty.PadLeft(progress, char.Parse("█"));
                Console.Write( progressBar);
                Console.SetCursorPosition(40, 11);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(((_pCompletado == 0) ? "1" : _pCompletado.ToString()) + "%");

                Console.SetCursorPosition(0, 8);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Estado: Realizando Backup            ");
                GenerarBackup((int)row[0]);

                Console.SetCursorPosition(0, 8);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Estado: Actualizando Documento          ");
                ActualizarDocumento((int)row[0]);

                Console.SetCursorPosition(0, 8);
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Estado: Documento Actualizado        ");
            }
            Console.CursorVisible = true;
            Console.SetCursorPosition(0, 13);
            Console.WriteLine("Actualización completa.");
            Console.Read();
        }

        /// <summary>
        /// Seteo los valores para el id de inicio y de fin
        /// </summary>
        static void SetStartEnd()
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(string.Empty.PadRight(80, char.Parse("=")));
                Console.SetCursorPosition(24, 1);
                Console.WriteLine("ACTUALIZACION DOCUMENTO PUBLISHING");
                Console.WriteLine(string.Empty.PadRight(80, char.Parse("=")));
                Console.ForegroundColor = ConsoleColor.White;
                DataTable _dt = GetUltimoRango().Tables[0];
                string _uRDesde = "0";
                string _uRHasta = "0";
                if (_dt.Rows.Count > 0)
                {
                    _uRDesde = _dt.Rows[0][1].ToString();
                    _uRHasta = _dt.Rows[0][2].ToString();
                }

                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(string.Format("Ultimo Rango de documentos ejecutados. desde: {0} hasta: {1}",_uRDesde,_uRHasta));
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("Ingrese el rango de id para actualizar separado por (;):? ___________ ");
                Console.SetCursorPosition(58, 5);
                Console.CursorSize = 90;
                string _range = Console.ReadLine();                
                if (_range == string.Empty)
                    throw new Exception("Debe Ingresar un Rango");

                if (!_range.Contains(char.Parse(";")))
                    throw new Exception("El delimintador no es correcto, se esperaba (;)");

                _idStart = int.Parse(_range.Split(char.Parse(";"))[0]);
                _idEnd = int.Parse(_range.Split(char.Parse(";"))[1]);

                Console.CursorVisible = false;
                Console.SetCursorPosition(0,5 );
                Console.WriteLine(string.Format("Actualizando Documentos desde el id:{0} hasta el id:{1}", _idStart.ToString(), _idEnd.ToString()).PadRight(80, char.Parse(" ")));
            }
            catch (Exception ex)
            {
                ConsolaError(ex.Message);
                _isError = true;
                Console.Read();
            }
        }

        static void ConsolaError(string errorMsg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(string.Format("!!! Error = {0}", errorMsg));
            Console.Read();
            Console.ForegroundColor = ConsoleColor.White;
        }

        /// <summary>
        /// Retorno todos los material de tipo word para actualizar
        /// </summary>
        /// <returns></returns>
        static DataSet GetAllMaterialesUpdate()
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("DocumentosBK_GetAllMateriales",_idStart,_idEnd );
        }

        /// <summary>
        /// Retorna el ultimo rango insertado
        /// </summary>
        /// <returns></returns>
        static DataSet GetUltimoRango()
        { 
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("DocumentosRango_Get_sp");            
        }

        /// <summary>
        /// Graba el backup de los documentos a actualizar
        /// </summary>
        static void GenerarBackup(int idMaterial)
        {
            //Console.WriteLine(string.Format("Realizado backup del material id[{0}].",idMaterial.ToString()));
            try
            {
                Database db = DatabaseFactory.CreateDatabase();
                db.ExecuteNonQuery("DocumentosBK_Ins_SP", idMaterial);
                //Console.WriteLine("El backup se realizo con exito");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Actualizo el documento Doc
        /// </summary>
        /// <param name="idMaterial"></param>
        static void ActualizarDocumento(int idMaterial)
        {
            try

            {
                if ((new Lumini.BusinessLogic.MaterialAcademicoManager()).Get(idMaterial).RegeneraDoc)
                {
                    if (System.Configuration.ConfigurationSettings.AppSettings["ACTUALIZAR_SOLO_ENCABEZADO"].Equals("1"))
                        Lumini.Interop.WordTools.AddHeader(idMaterial);
                    else
                        Lumini.Interop.WordTools.AddHeaderToFooters(idMaterial);

                    Lumini.Interop.WordTools.ConvertWordToPDF(idMaterial);
                }
            }
            catch ( Exception ex)
            {
                _idInProcess += string.Format("{0},", idMaterial.ToString());
            }
        }

    }
}
