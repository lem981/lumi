using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Lumini.BPM;

namespace CargaInicialBPM
{
    class Program
    {
        static void Main(string[] args)
        {
            MensajeInicial();
            DataTable _dt = Db_connection().Tables[0];
            //string[] IDsMateriales = new string[] { "90214", "90216", "90218", "90219", "90220", "90252", "90282", "90365", "90366", "90390", "90489", "90518", "90702", "90704", "90804", "90859", "90974", "90976", "91006", "91007", "91012", "91015", "91016", "91024", "91056", "91062", "91066", "91067", "91103", "91122", "91134", "91136", "91139", "91140", "91144", "91152", "91153", "91177", "91187", "91194", "91204", "91276", "91302", "91334", "91343", "91356", "91385", "91396", "91459", "91460", "91493", "91497", "91531", "91570", "91665", "91679", "91737", "91757", "91842", "91946", "91985", "92005", "92020", "92027", "92085", "92185", "92223", "92260", "92344", "92348", "92411", "92462", "92470", "92524", "92550", "92551", "92552", "92553", "92646", "92718", "92724", "92727", "92750", "92762", "92810", "92811", "92812", "92884", "92894", "92953", "92959", "92967", "93012", "93013", "93023", "93024", "93025", "93036", "93039", "93040", "93041", "93042", "93043", "93044", "93045", "93056", "93093", "93103", "93117", "93134", "93151", "93196", "93197", "93198", "93199", "93200", "93201", "93202", "93203", "93204", "93206", "93207", "93208", "93209", "93210", "93231", "93232", "93233", "93254", "93300", "96148", "96176", "96183", "96215", "96217", "96239", "96240", "96242", "96243", "96252", "96254", "96258", "96260", "96262", "96265", "96266", "96294", "96310", "96322", "96327", "96337", "96348", "96366", "96369", "96418", "96425", "96439", "96452", "96462", "96496", "96504", "96534", "96537", "96540", "96541", "96542", "96543", "96544", "96545", "96546", "96548", "96549", "96551", "96552", "96553", "96554", "96555", "96581", "96593", "96616", "96658", "96659", "96660", "96661", "96662", "96663", "96664", "96666", "96720", "96748", "97027", "97038", "97228" };
            
            string _timeSpleep = string.Empty;

            for (int i = 0; i < _dt.Rows.Count; i++)
            {
                DateTime _start = DateTime.Now;

                int _pCompletado = (int)(((i + 1) / (decimal)_dt.Rows.Count) * 100);
                _pCompletado = (_pCompletado==0)?1:_pCompletado;
                
                Console.Write(string.Format("\r {0} de {1}: {2}% competado :: Tiempo estimado: {3}", (i + 1).ToString(), _dt.Rows.Count.ToString(),_pCompletado.ToString(),_timeSpleep));

                int _idMaterial =(int) _dt.Rows[i][0];
                string _descripcionTM = _dt.Rows[i][1].ToString(); 
                bool _isOrigenIae = (_dt.Rows[i][2].ToString().Equals("0"))?false:true;
                int _idTipoMaterial = (int) _dt.Rows[i][3];
                string _userName = "workflowLumini";

               Manager.CargaInicial(_idMaterial, _descripcionTM, _isOrigenIae, _idTipoMaterial, _userName);

               DateTime _end = DateTime.Now;


               if (_timeSpleep.Equals(string.Empty))
               {
                   string _minutos = (int.Parse( ((_end - _start).Minutes + (60 / (_end - _start).Seconds)).ToString())*_dt.Rows.Count).ToString();
                   DateTime _tEstimado = new DateTime(_start.Year, _start.Month, _start.Day, 0, 0, 0, 0);
                   _tEstimado = _tEstimado.AddMinutes(double.Parse(_minutos));
                   
                   _timeSpleep = string.Format("{0}",_tEstimado.ToLongTimeString());
               }
            }

            Console.WriteLine("\n Migración Completada");

            Console.ReadLine();
        }

        static void MensajeInicial()
        {
            Console.WriteLine("********************************************************************************");
            Console.WriteLine("************************ IAE - LUMINI CARGA INICIAL BPM ************************");
            Console.WriteLine("********************************************************************************");
        }

        /// <summary>
        /// Retorno la query de SQL
        /// </summary>
        /// <returns></returns>
        static string QueryString()
        {
            return string.Format("select ma.id idMaterial, tm.descripcion DescripcionTM," +
                                "case when ma.id_origen = {0} then 1 else 0 end  isIAE,tm.id idTipoMaterial" +
                                " from materialAcademico ma inner join tipoMaterial tm on ma.id_tipoMaterial = tm.id " +
                                //" where ma.Id in (\"90214\",\"90216\",\"90218\",\"90219\",\"90220\",\"90252\",\"90282\",\"90365\",\"90366\",\"90390\",\"90489\",\"90518\",\"90702\",\"90704\",\"90804\",\"90859\",\"90974\",\"90976\",\"91006\",\"91007\",\"91012\",\"91015\",\"91016\",\"91024\",\"91056\",\"91062\",\"91066\",\"91067\",\"91103\",\"91122\",\"91134\",\"91136\",\"91139\",\"91140\",\"91144\",\"91152\",\"91153\",\"91177\",\"91187\",\"91194\",\"91204\",\"91276\",\"91302\",\"91334\",\"91343\",\"91356\",\"91385\",\"91396\",\"91459\",\"91460\",\"91493\",\"91497\",\"91531\",\"91570\",\"91665\",\"91679\",\"91737\",\"91757\",\"91842\",\"91946\",\"91985\",\"92005\",\"92020\",\"92027\",\"92085\",\"92185\",\"92223\",\"92260\",\"92344\",\"92348\",\"92411\",\"92462\",\"92470\",\"92524\",\"92550\",\"92551\",\"92552\",\"92553\",\"92646\",\"92718\",\"92724\",\"92727\",\"92750\",\"92762\",\"92810\",\"92811\",\"92812\",\"92884\",\"92894\",\"92953\",\"92959\",\"92967\",\"93012\",\"93013\",\"93023\",\"93024\",\"93025\",\"93036\",\"93039\",\"93040\",\"93041\",\"93042\",\"93043\",\"93044\",\"93045\",\"93056\",\"93093\",\"93103\",\"93117\",\"93134\",\"93151\",\"93196\",\"93197\",\"93198\",\"93199\",\"93200\",\"93201\",\"93202\",\"93203\",\"93204\",\"93206\",\"93207\",\"93208\",\"93209\",\"93210\",\"93231\",\"93232\",\"93233\",\"93254\",\"93300\",\"96148\",\"96176\",\"96183\",\"96215\",\"96217\",\"96239\",\"96240\",\"96242\",\"96243\",\"96252\",\"96254\",\"96258\",\"96260\",\"96262\",\"96265\",\"96266\",\"96294\",\"96310\",\"96322\",\"96327\",\"96337\",\"96348\",\"96366\",\"96369\",\"96418\",\"96425\",\"96439\",\"96452\",\"96462\",\"96496\",\"96504\",\"96534\",\"96537\",\"96540\",\"96541\",\"96542\",\"96543\",\"96544\",\"96545\",\"96546\",\"96548\",\"96549\",\"96551\",\"96552\",\"96553\",\"96554\",\"96555\",\"96581\",\"96593\",\"96616\",\"96658\",\"96659\",\"96660\",\"96661\",\"96662\",\"96663\",\"96664\",\"96666\",\"96720\",\"96748\",\"97027\",\"97038\",\"97228\")",
                                " where ma.Id in (91716,96920,91713)",
                                ConfigurationSettings.AppSettings["ID_ORIGEN_IAE"]);
        }

        /// <summary>
        /// Realiza la conección contra la base de datos
        /// </summary>
        /// <returns></returns>
        static DataSet Db_connection()
        {
            DataSet _ds = new DataSet();
            SqlCommand _sqlCommand = new SqlCommand();
            _sqlCommand.Connection = new SqlConnection(ConfigurationSettings.AppSettings["CONNECTION_STRING"]);

            try
            {
                _sqlCommand.CommandType = CommandType.Text;
                _sqlCommand.CommandText = QueryString();

                SqlDataAdapter _sqlAdapter = new SqlDataAdapter(_sqlCommand);
                _sqlAdapter.Fill(_ds);
            }
            catch (Exception e)
            {
                throw;
            }
            finally
            {
                _sqlCommand.Connection.Close();
            }

            return _ds;
        }  


    }
}
