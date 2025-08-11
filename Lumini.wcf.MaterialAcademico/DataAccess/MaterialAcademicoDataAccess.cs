using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;

namespace Lumini.wcf.MaterialAcademico.DataAccess
{   
    public class MaterialAcademicoDataAccess
    {
        public MaterialAcademicoEntity Get(int id)
        {
            MaterialAcademicoEntity _entity = new MaterialAcademicoEntity();

            try
            {
                DataSet _ds = GetDataAccess(id);

                foreach (DataRow row in _ds.Tables[0].Rows)
                    _entity = Mapping(row);

                foreach (DataRow row in _ds.Tables[1].Rows)
                    _entity.Areas_Academicas.Add(MappingAA(row));

                foreach (DataRow row in _ds.Tables[2].Rows)
                    _entity.Autores.Add(MappingAutor(row));
            }
            catch (Exception e)
            {
                logManager.EscribirLog(e.Message);
                throw e;
            }

            return _entity;
        }

        DataSet GetDataAccess(int id)
        {
            DataSet _ds = new DataSet();
            SqlCommand _sqlCommand = new SqlCommand();
            _sqlCommand.Connection = new SqlConnection(ConfigurationSettings.AppSettings["ConnectionString"]);

            try
            {
                SqlParameter[] _sqlparam = new SqlParameter[1];
                _sqlparam[0] = new SqlParameter("@Id", SqlDbType.Int);
                _sqlparam[0].Value = id;

                _sqlCommand.CommandType = CommandType.StoredProcedure;
                _sqlCommand.CommandText = "MaterialAcademico_WCF_GetById_Sp";
                _sqlCommand.Parameters.AddRange(_sqlparam);

                SqlDataAdapter _sqlAdapter = new SqlDataAdapter(_sqlCommand);
                _sqlAdapter.Fill(_ds);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _sqlCommand.Connection.Close();
            }

            return _ds;
        }

        MaterialAcademicoEntity Mapping(DataRow _row )
        {
            MaterialAcademicoEntity _Entity = new MaterialAcademicoEntity();

            _Entity.Codigo = _row["Codigo"].ToString();
            _Entity.Codigo_Origen = _row["Codigo_Origen"].ToString();
            _Entity.Estado = _row["Estado"].ToString();
            _Entity.Activo = _row["Activo"].ToString();

            if (_row["Fecha_Actualizacion"] != null && _row["Fecha_Actualizacion"] != DBNull.Value)
                _Entity.Fecha_Actualizacion = DateTime.Parse(_row["Fecha_Actualizacion"].ToString());

            if(_row["Fecha_Publicacion"] != null && _row["Fecha_Publicacion"]!=DBNull.Value)
                _Entity.Fecha_Publicacion = _row["Fecha_Publicacion"].ToString();

            if (_row["Fecha_Ultima_Modificacion"] != null && _row["Fecha_Ultima_Modificacion"]!=DBNull.Value)
                _Entity.Fecha_Ultima_Modif = DateTime.Parse(_row["Fecha_Ultima_Modificacion"].ToString());

            _Entity.Idioma = _row["Idioma"].ToString();
            _Entity.ISBN = _row["ISBN"].ToString();

            if (_row["NroPaginas"] != null && _row["NroPaginas"]!=DBNull.Value)
                _Entity.NroPagina = int.Parse(_row["NroPaginas"].ToString());

            _Entity.Origen = _row["Origen"].ToString();
            _Entity.Region = _row["Region"].ToString();
            _Entity.Tipo = _row["Tipo"].ToString();
            _Entity.Titulo = _row["Titulo"].ToString();
            _Entity.UNID = _row["UNID"].ToString();
            _Entity.MaterialProvisorio = _row["MaterialProvisorio"].ToString();
            _Entity.Fecha_Vto = _row["FechaVto"].ToString();

            _Entity.Areas_Academicas = new List<AreasAcademicaEntity>();
            _Entity.Autores = new List<AutorEntity>();

            return _Entity;
        }

        AreasAcademicaEntity MappingAA(DataRow _row)
        {
            AreasAcademicaEntity _entity = new AreasAcademicaEntity();

            _entity.Id = int.Parse(_row["Id"].ToString());
            _entity.Descripcion = _row["DescripcionInterna"].ToString();

            return _entity;
        }

        AutorEntity MappingAutor(DataRow _row)
        {
            AutorEntity _entity = new AutorEntity();

            _entity.Id = int.Parse(_row["Id"].ToString());
            _entity.PrimerNombre = _row["PrimerNombre"].ToString();
            _entity.SegundoNombre = _row["SegundoNombre"].ToString();
            _entity.Apellido = _row["Apellidos"].ToString();

            return _entity;
        }
    }
}
