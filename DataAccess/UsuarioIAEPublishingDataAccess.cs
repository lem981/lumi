using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    /// <summary>
    /// Acceso a datos para la entidad UsuarioIAEPublishing
    /// </summary>
    public class UsuarioIAEPublishingDataAccess : DataAccessComponent
    {
        private EntityAdapter<UsuarioIAEPublishing> _adapter = new EntityAdapter<UsuarioIAEPublishing>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Usuario_ID");
            mappings.Add("UsuarioLogin", "Usuario_Login");
            mappings.Add("UsuarioPassword", "Usuario_Password");
            mappings.Add("UsuarioFechaUltimaModPass", "Usuario_FechaUltimaModPass");
            mappings.Add("UsuarioNombre", "Usuario_Nombre");
            mappings.Add("UsuarioSegundoNombre", "Usuario_SegundoNombre");
            mappings.Add("UsuarioApellido", "Usuario_Apellido");
            mappings.Add("UsuarioIniciales", "Usuario_Iniciales");
            mappings.Add("UsuarioEmail", "Usuario_Email");
            mappings.Add("UsuarioEmailAlternativo", "Usuario_EmailAlternativo");
            mappings.Add("UsuarioTelefono", "Usuario_Telefono");
            mappings.Add("UsuarioCelular", "Usuario_Celular");
            mappings.Add("AprobadoPorPublishing", "Aprobado_IAEP");
            mappings.Add("UsuarioActivo", "Usuario_Activo");
            mappings.Add("UsuarioBloqueado", "Usuario_Bloqueado");
            mappings.Add("UsuarioCantIntentosFallidos", "Usuario_CantIntentosFallidos");
            mappings.Add("ExcentoDoNotCopy", "ExcentoDoNotCopy");
            mappings.Add("IdTipoDocumento", "Id_TipoDocumento");
            mappings.Add("NumeroDocumento", "NumeroDocumento");
            mappings.Add("IdTipoUsuario", "Id_TipoUsuario");
            mappings.Add("PagoDiferido", "PagoDiferido");
            mappings.Add("RestoParametrosSeguridad", "RestoParametrosSeguridad");
            mappings.Add("UsuarioUsuarioNT", "Usuario_UsuarioNT");
            mappings.Add("Genero", "Genero");
            mappings.Add("Escuela", "Escuela");
            mappings.Add("Facultad", "Facultad");
            mappings.Add("Cargo", "Cargo");
            mappings.Add("PaginaWeb", "PaginaWeb");

            return mappings;
        }

        /// <summary>
        /// Retorna un objeto <see cref="UsuarioIAEPublishing"/>, segun su primary key.
        /// </summary>
        /// <param name="usuarioID">El UsuarioId del objeto <see cref="UsuarioIAEPublishing" /></param>
        /// <returns>Un objeto <see cref="UsuarioIAEPublishing"/>.</returns>
        public UsuarioIAEPublishing Get(int usuarioID)
        {
            UsuarioIAEPublishing usuarioIAEPublishing = new UsuarioIAEPublishing();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("UsuarioIAEPublishing_Get_sp", usuarioID))
            {
                usuarioIAEPublishing = this._adapter.ExecuteOne(reader, _mappings);
            }
            if (usuarioIAEPublishing != null && usuarioIAEPublishing.Id > 0)
            {
                usuarioIAEPublishing.UsuarioPassword = Common.Encryptation.Decrypt(usuarioIAEPublishing.UsuarioPassword);
                if (usuarioIAEPublishing.IdTipoUsuario.Equals(int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_TIPO_USUARIO_PROFESOR))))
                    usuarioIAEPublishing.IsProfesor = true;
            }

            return usuarioIAEPublishing;
        }

        /// <summary>
        /// Retorno el usuario segun el nombre de loggin
        /// </summary>
        /// <param name="usuarioLogin"></param>
        /// <returns></returns>
        public UsuarioIAEPublishing GetByLoggin(string usuarioLogin)
        {
            UsuarioIAEPublishing usuarioIAEPublishing;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("UsuarioIAEPublishing_by_Login_Get_sp", usuarioLogin))
            {
                usuarioIAEPublishing = this._adapter.ExecuteOne(reader, _mappings);
            }

            if (usuarioIAEPublishing != null)
            {
                if (usuarioIAEPublishing.Id > 0)
                {
                    usuarioIAEPublishing.UsuarioPassword = Common.Encryptation.Decrypt(usuarioIAEPublishing.UsuarioPassword);
                    if (usuarioIAEPublishing.IdTipoUsuario.Equals(int.Parse(WebConfigEntity.GetValueByKay(KEYs.ID_TIPO_USUARIO_PROFESOR))))
                        usuarioIAEPublishing.IsProfesor = true;
                }
            }
            return usuarioIAEPublishing;
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as UsuarioIAEPublishing.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<UsuarioIAEPublishing> List()
        {
            ICollection<UsuarioIAEPublishing> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("UsuarioIAEPublishing_Sel_sp"))
            {
                objects = this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as UsuarioIAEPublishing.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<UsuarioIAEPublishing> GetList()
        {
            List<UsuarioIAEPublishing> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("UsuarioIAEPublishing_Sel_sp"))
            {
                objects = (List<UsuarioIAEPublishing>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna los usuario para mostrar en la grilla de usuarios
        /// </summary>
        /// <returns></returns>
        public DataSet GetUsuariosDs(string nombre, string apellido, string email, int isActivo, int isBloquedo, int isAprobado, int isPagoDiferido, int idTipoUsuario)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("UsuarioIaePublishing_Sel_grd_Sp", nombre, apellido, email, isActivo, isBloquedo, isAprobado, isPagoDiferido, idTipoUsuario);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as UsuarioIAEPublishing.
        ///  e inserta un item especifico
        /// </summary>
        /// <param name="value">Valor del item a insertar</param>
        /// <param name="text">Texto del item a insertar</param>
        /// <returns>Un objeto List generico.</returns>
        public List<UsuarioIAEPublishing> GetList(string value, string text)
        {
            List<UsuarioIAEPublishing> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("UsuarioIAEPublishing_Sel_sp"))
            {
                objects = (List<UsuarioIAEPublishing>)this._adapter.Execute(reader, _mappings);
                this.AddItem(objects, typeof(UsuarioIAEPublishing), value, text);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as UsuarioIAEPublishing.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            DataSet ds = new DataSet(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            ds = db.ExecuteDataSet("UsuarioIAEPublishing_Sel_sp");
            return (ds);
        }

        /// <summary>
        /// Inserta un objeto <see cref="UsuarioIAEPublishing"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="usuarioIAEPublishing">El objeto <see cref="UsuarioIAEPublishing"/> a insertar.</param>
        public void Insert(UsuarioIAEPublishing usuarioIAEPublishing)
        {
            if (usuarioIAEPublishing == null)
                throw new ArgumentException(this.ToString());

            string _passwordEncrypt = Common.Encryptation.Encrypt(usuarioIAEPublishing.UsuarioPassword);

            Database db = DatabaseFactory.CreateDatabase();
            usuarioIAEPublishing.Id = int.Parse(db.ExecuteDataSet("UsuarioIAEPublishing_Ins_sp", usuarioIAEPublishing.UsuarioLogin, _passwordEncrypt, usuarioIAEPublishing.UsuarioFechaUltimaModPass, usuarioIAEPublishing.UsuarioNombre, usuarioIAEPublishing.UsuarioSegundoNombre, usuarioIAEPublishing.UsuarioApellido, usuarioIAEPublishing.UsuarioIniciales, usuarioIAEPublishing.UsuarioEmail, usuarioIAEPublishing.UsuarioEmailAlternativo, usuarioIAEPublishing.UsuarioTelefono, usuarioIAEPublishing.UsuarioCelular, usuarioIAEPublishing.AprobadoPorPublishing, usuarioIAEPublishing.UsuarioActivo, usuarioIAEPublishing.UsuarioBloqueado, usuarioIAEPublishing.UsuarioCantIntentosFallidos, usuarioIAEPublishing.ExcentoDoNotCopy, usuarioIAEPublishing.IdTipoDocumento, usuarioIAEPublishing.NumeroDocumento, usuarioIAEPublishing.IdTipoUsuario, usuarioIAEPublishing.PagoDiferido, usuarioIAEPublishing.RestoParametrosSeguridad, usuarioIAEPublishing.UsuarioUsuarioNT, usuarioIAEPublishing.Genero, usuarioIAEPublishing.Escuela, usuarioIAEPublishing.Facultad, usuarioIAEPublishing.Cargo, usuarioIAEPublishing.PaginaWeb).Tables[0].Rows[0][0].ToString());
        }

        /// <summary>
        /// Actualiza un objeto <see cref="UsuarioIAEPublishing"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="usuarioIAEPublishing">El objeto <see cref="UsuarioIAEPublishing"/> a actualizar.</param>
        public int Update(UsuarioIAEPublishing usuarioIAEPublishing)
        {
            if (usuarioIAEPublishing == null)
                throw new ArgumentException(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            string _passwordEncrypt = Common.Encryptation.Encrypt(usuarioIAEPublishing.UsuarioPassword);
            return (db.ExecuteNonQuery("UsuarioIAEPublishing_Upd_sp", usuarioIAEPublishing.Id, usuarioIAEPublishing.UsuarioLogin, _passwordEncrypt, usuarioIAEPublishing.UsuarioFechaUltimaModPass, usuarioIAEPublishing.UsuarioNombre, usuarioIAEPublishing.UsuarioSegundoNombre, usuarioIAEPublishing.UsuarioApellido, usuarioIAEPublishing.UsuarioIniciales, usuarioIAEPublishing.UsuarioEmail, usuarioIAEPublishing.UsuarioEmailAlternativo, usuarioIAEPublishing.UsuarioTelefono, usuarioIAEPublishing.UsuarioCelular, usuarioIAEPublishing.AprobadoPorPublishing, usuarioIAEPublishing.UsuarioActivo, usuarioIAEPublishing.UsuarioBloqueado, usuarioIAEPublishing.UsuarioCantIntentosFallidos, usuarioIAEPublishing.ExcentoDoNotCopy, usuarioIAEPublishing.IdTipoDocumento, usuarioIAEPublishing.NumeroDocumento, usuarioIAEPublishing.IdTipoUsuario, usuarioIAEPublishing.PagoDiferido, usuarioIAEPublishing.RestoParametrosSeguridad, usuarioIAEPublishing.UsuarioUsuarioNT, usuarioIAEPublishing.Genero, usuarioIAEPublishing.Escuela, usuarioIAEPublishing.Facultad, usuarioIAEPublishing.Cargo, usuarioIAEPublishing.PaginaWeb));
        }

        /// <summary>
        /// Elimina un objeto <see cref="UsuarioIAEPublishing"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="usuarioID">El UsuarioId del objeto <see cref="UsuarioIAEPublishing" /></param>
        public int Delete(int usuarioID)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return (db.ExecuteNonQuery("UsuarioIAEPublishing_Del_sp", usuarioID));
        }

        /// <summary>
        /// Valido el loggin a publishing
        /// </summary>
        /// <param name="userLoggin"></param>
        /// <param name="password"></param>
        public void ValidarLogin(string userLoggin, string password)
        {
            Database db = DatabaseFactory.CreateDatabase();
            DbCommand dbCommand = db.GetStoredProcCommand("CheckUsuarioPassword_sp");

            //input parameters
            db.AddInParameter(dbCommand, "@vcUsuario", DbType.String, userLoggin);
            db.AddInParameter(dbCommand, "@vcPassword", DbType.String, Common.Encryptation.Encrypt(password));
            //Out parameters
            db.AddOutParameter(dbCommand, "bExiste", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "bBloqueado", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "bCaduco", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "bPassIncorrecta", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "bActivo", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "bAprobado", DbType.Boolean, 1);
            db.ExecuteNonQuery(dbCommand);

            if (!(bool)db.GetParameterValue(dbCommand, "@bExiste"))
            {
                Exception _newEx = new Exception("Usuario Inexistente");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if (!(bool)db.GetParameterValue(dbCommand, "@bActivo"))
            {
                Exception _newEx = new Exception("Usuario Inactivo");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if ((bool)db.GetParameterValue(dbCommand, "@bCaduco"))
            {
                Exception _newEx = new Exception("Usuario Caducado");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if ((bool)db.GetParameterValue(dbCommand, "@bBloqueado"))
            {
                Exception _newEx = new Exception("Usuario Bloqueado");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if ((bool)db.GetParameterValue(dbCommand, "@bPassIncorrecta"))
            {
                Exception _newEx = new Exception("Password Incorrecta");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if (!(bool)db.GetParameterValue(dbCommand, "@bAprobado"))
            {
                Exception _newEx = new Exception("El usuario no se encuentra aprobado para poder ingresar");
                _newEx.Source = "Lumini";
                throw _newEx;
            }
        }

        /// <summary>
        /// Blanque la password
        /// </summary>
        /// <param name="usuario"></param>
        /// <param name="passwordActual"></param>
        /// <param name="passwordNueva"></param>
        public void PasswordUpdate(string usuario, string passwordActual, string passwordNueva)
        {
            Database db = DatabaseFactory.CreateDatabase();
            DbCommand dbCommand = db.GetStoredProcCommand("UsuarioPassword_Upd_sp");

            //in parameters
            db.AddInParameter(dbCommand, "@vcUsuario", DbType.String, usuario);
            db.AddInParameter(dbCommand, "@vcPasswordActual", DbType.String, Common.Encryptation.Encrypt(passwordActual));
            db.AddInParameter(dbCommand, "@vcNuevoPassword", DbType.String, Common.Encryptation.Encrypt(passwordNueva));

            //out parameters
            db.AddOutParameter(dbCommand, "@bActualizo", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "@CantPassAnteriores", DbType.Int32, 1);
            db.AddOutParameter(dbCommand, "@bFueraRango", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "@bBloqueado", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "@bActivo", DbType.Boolean, 1);
            db.AddOutParameter(dbCommand, "@bExiste", DbType.Boolean, 1);
            db.ExecuteNonQuery(dbCommand);

            if (!(bool)db.GetParameterValue(dbCommand, "@bExiste"))
            {
                Exception _newEx = new Exception("No se encontro el usuario");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if (!(bool)db.GetParameterValue(dbCommand, "@bActivo"))
            {
                Exception _newEx = new Exception("La cuenta se encuentra inactiva");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if ((bool)db.GetParameterValue(dbCommand, "@bBloqueado"))
            {
                Exception _newEx = new Exception("La cuenta se encuentra bloqueada");
                _newEx.Source = "Lumini";
                throw _newEx;
            }

            if ((bool)db.GetParameterValue(dbCommand, "@bFueraRango"))
            {
                Exception _newEx = new Exception("La contraseña se encuentra fuera de rango");
                _newEx.Source = "Lumini";
                throw _newEx;
            }


        }

        /// <summary>
        /// Retorna las tables para llenar los filtros de usuarioIAEPublishing
        /// </summary>
        /// <returns></returns>
        public DataSet GetUsuarioIntellisense()
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("UsuarioIntellisense_Sel_sp");

        }

        /// <summary>
        /// Retorna si el usuario es excentoDoNotCopy
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        public bool IsUsuarioExcentoDoNotCopy(Guid idDRM)
        {
            Database db = DatabaseFactory.CreateDatabase();
            DataSet _ds = db.ExecuteDataSet("UsuarioIsExcento", idDRM);
            if(_ds.Tables[0].Rows.Count>0)
                return bool.Parse(_ds.Tables[0].Rows[0][0].ToString());

            return false;
        }

        /// <summary>
        /// Retorna el objeto UsuarioIAEPublishing correspondiente el contactSiebel
        /// según el número de documento
        /// </summary>
        /// <param name="nroDocumento"></param>
        /// <param name="idTipoDocumento"></param>
        /// <returns></returns>
        public UsuarioIAEPublishing GetAntiguoByNroDocumento(object nroDocumento, int idTipoDocumento)
        {
            return (new MappingUsuarioSiebelToLumini()).mapping(nroDocumento.ToString(), idTipoDocumento);
        }
    }

    /// <summary>
    /// Mappea el objeto usuarioIAEPublishing con el ContactSiebel
    /// </summary>
    public class MappingUsuarioSiebelToLumini
    {
        public UsuarioIAEPublishing mapping(string nroDocumento, int idTipoDocumento)
        {                                                            
            UsuarioIAEPublishing _pUser = new UsuarioIAEPublishing();

            try
            {                   
                DynamicsWs.InterfaceAASoapClient dynamicsWs = new Lumini.DataAccess.DynamicsWs.InterfaceAASoapClient();
                DynamicsWs.Contact contactoSiebel = dynamicsWs.ObtenerAlumno(nroDocumento.ToString());
                

                if (contactoSiebel.dni == null)
                {
                    Exception ex = new Exception("No se encontro el alumno.");
                    ex.Source = "Lumini";
                    throw ex;
                }

                _pUser.UsuarioPassword = string.Empty;
                _pUser.UsuarioFechaUltimaModPass = DateTime.Now;               
                _pUser.AprobadoPorPublishing = true;                
                _pUser.Cargo = contactoSiebel.cargo;
                _pUser.ExcentoDoNotCopy = false;
                _pUser.IdTipoDocumento = idTipoDocumento;
                _pUser.IsProfesor = false;
                _pUser.NumeroDocumento = contactoSiebel.dni;
                _pUser.UsuarioActivo = true;
                _pUser.UsuarioApellido = contactoSiebel.apellido;
                _pUser.UsuarioBloqueado = false;
                _pUser.UsuarioCantIntentosFallidos = 0;
                _pUser.UsuarioNombre = contactoSiebel.nombre;
                _pUser.UsuarioSegundoNombre = contactoSiebel.segundo_nombre;
                _pUser.UsuarioTelefono = contactoSiebel. telefono;
                _pUser.IdTipoUsuario = int.Parse(System.Configuration.ConfigurationSettings.AppSettings[contactoSiebel.tantiguo.ToString().ToUpper()]);                

            }   
            catch (Exception e)
            {
                throw e;
            }           
            return _pUser;
        }
    }
}