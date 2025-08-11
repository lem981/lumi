using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;
using System.IO;

namespace Lumini.DataAccess
{
    public class UsuarioCPGDDataAccess : DataAccessComponent
    {
        private EntityAdapter<UsuarioCPGD> _adapter = new EntityAdapter<UsuarioCPGD>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("id", "Id");
            mappings.Add("Nombre", "Nombre");
            mappings.Add("Apellido", "Apellido");
            mappings.Add("Login", "loggin");
            mappings.Add("Programa", "Programa");
            mappings.Add("Anio", "Anio");
            mappings.Add("Email", "Email");

            return mappings;
        }

        /// <summary>
        /// Retorna el objeto UsuarioCPGD correspondiente al id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public UsuarioCPGD Get(int id)
        {
            Database db = DatabaseFactory.CreateDatabase();
            UsuarioCPGD _object;
            using (IDataReader reader = db.ExecuteReader("Usuario_CPGD_GET_sp", id))
                _object = this._adapter.ExecuteOne(reader, _mappings);

            return _object; 
        }

        /// <summary>
        /// Retorna la lista de UsuariosCPGD
        /// </summary>
        /// <returns></returns>
        public List<UsuarioCPGD> GetList()
        {
            Database db = DatabaseFactory.CreateDatabase();
            List<UsuarioCPGD> _object = new List<UsuarioCPGD>();
            using (IDataReader reader = db.ExecuteReader("Usuario_CPGD_SEL_sp"))
                _object =(List<UsuarioCPGD>)this._adapter.Execute(reader, _mappings);

            return _object;
        }

        /// <summary>
        /// Inserto el usuarioCPGD
        /// </summary>
        /// <param name="usuarioCPGD"></param>
        public void Insert(UsuarioCPGD usuarioCPGD)
        {
            Database db = DatabaseFactory.CreateDatabase();
            System.Data.DataTable _dt = db.ExecuteDataSet("Usuario_CPGD_INS_sp", usuarioCPGD.Nombre, usuarioCPGD.Apellido, usuarioCPGD.Login, usuarioCPGD.Programa, usuarioCPGD.Anio, usuarioCPGD.Email).Tables[0];
            if (_dt.Rows.Count > 0)
                usuarioCPGD.id = int.Parse(_dt.Rows[0][0].ToString());
        }


        /// <summary>
        /// Retorno el listado de usuario generados desde el excel
        /// </summary>
        /// <param name="filename"></param>
        /// <returns></returns>
        public List<UsuarioCPGD> GetUsuarioByExcel(string filename)
        {
            List<UsuarioCPGD> _oUsers = new List<UsuarioCPGD>();

            System.Data.DataTable _dtxls = GetDsXls(filename);

            foreach (DataRow _row in _dtxls.Rows)
            {
                UsuarioCPGD _user = new UsuarioCPGD();
                _user.Nombre = _row["nombre"].ToString();
                _user.Apellido = _row["apellido"].ToString();
                _user.Login = _row["usuario"].ToString();
                _user.Programa = _row["programa"].ToString();
                _user.Anio = int.Parse(_row["año"].ToString());
                _user.Email = _row["email"].ToString();

                _oUsers.Add(_user);            
            }

            return _oUsers;
        }

        /// <summary>
        /// Retorno el dataset desde el xls
        /// </summary>
        /// <param name="documentName"></param>
        /// <returns></returns>
        private DataTable GetDsXls(string filename)
        {
            DataSet _ds = new DataSet();
            System.Data.OleDb.OleDbConnection x = new System.Data.OleDb.OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filename + ";Extended Properties='Excel 8.0;HDR=Yes;IMEX=1'");
            System.Data.OleDb.OleDbCommand _oconn = new System.Data.OleDb.OleDbCommand();
            try
            {
                if (!File.Exists(filename))
                    throw new Exception(string.Format("No se encontro el archivo {0}",filename));

                _oconn.Connection = x;
                _oconn.CommandType = CommandType.Text;
                _oconn.CommandText = "select * from [Hoja1$]";
                _oconn.Connection.Open();

                System.Data.OleDb.OleDbDataAdapter _adapter = new System.Data.OleDb.OleDbDataAdapter(_oconn);
                _adapter.Fill(_ds);
            }
            catch (Exception exp)
            {
                throw;
            }
            finally
            {
                _oconn.Connection.Close();
                if (File.Exists(filename))
                    File.Delete(filename);
            }

            return _ds.Tables[0];
        }
    }
}
