using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    /// <summary>
    /// Acceso a datos para la entidad MaterialAcademico
    /// </summary>
    public class MaterialAcademicoDataAccess : DataAccessComponent
    {
        private EntityAdapter<MaterialAcademico> _adapter = new EntityAdapter<MaterialAcademico>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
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


        /// <summary>
        /// Retorno el material personalizado para sharepoint
        /// </summary>
        /// <param name="idTeachingNote"></param>
        /// <param name="isingles"></param>
        /// <param name="idMencionAutor"></param>
        /// <param name="idMaterial"></param>
        /// <param name="idEstado"></param>
        /// <param name="activo"></param>
        /// <param name="idUsuarioIAEP"></param>
        /// <returns></returns>
        public DataSet GetMaterialAcademicoSharePoint(object idTeachingNote, object isingles, object idMencionAutor, object idMaterial, object idEstado, object activo, int idUsuarioIAEP)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("MaterialAcademico_SharePiont_Sel_Sp", idTeachingNote, isingles, idMencionAutor, idMaterial, idEstado, activo, idUsuarioIAEP);
        }


        /// <summary>
        /// Retorna un objeto <see cref="MaterialAcademico"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="MaterialAcademico" /></param>
        /// <returns>Un objeto <see cref="MaterialAcademico"/>.</returns>
        public MaterialAcademico Get(int id)
        {
            MaterialAcademico materialAcademico;
            Database db = DatabaseFactory.CreateDatabase();
            //            materialAcademico = Mapping(db.ExecuteReader("MaterialAcademico_Get_sp", id));

            using (IDataReader reader = db.ExecuteReader("MaterialAcademico_Get_sp", id))
            {
                materialAcademico = this._adapter.ExecuteOne(reader, _mappings);

                #region < Corrijo el error de los boolean null >

                if (reader["ResguardoObra"] == null || reader["ResguardoObra"] == DBNull.Value)
                    materialAcademico.ResguardoObra = null;

                if (reader["AutorizacionEmpresaPI"] == null || reader["AutorizacionEmpresaPI"] == DBNull.Value)
                    materialAcademico.AutorizacionEmpresaPI = null;

                if (reader["AutorizacionEmpresaProfesor"] == null || reader["AutorizacionEmpresaProfesor"] == DBNull.Value)
                    materialAcademico.AutorizacionEmpresaProfesor = null;

                if (reader["AutorizacionUsoPI"] == null || reader["AutorizacionUsoPI"] == DBNull.Value)
                    materialAcademico.AutorizacionUsoPI = null;

                if (reader["AutorizacionUsoProf"] == null || reader["AutorizacionUsoProf"] == DBNull.Value)
                    materialAcademico.AutorizacionUsoProf = null;

                if (reader["ResguardoTitulo"] == null || reader["ResguardoTitulo"] == DBNull.Value)
                    materialAcademico.ResguardoTitulo = null;

                if (reader["TieneConvenio"] == null || reader["TieneConvenio"] == DBNull.Value)
                    materialAcademico.TieneConvenio = null;

                #endregion
            }

            materialAcademico.TipoMaterial = (new TipoMaterialDataAccess()).Get(materialAcademico.IdTipoMaterial).Descripcion;
            materialAcademico.AreasAcademicas.AddRange((new AreaAcademicaAccesoDatos()).GetByMaterialAcademico(id));
            materialAcademico.GruposAcademicos.AddRange((new GrupoAcademicoDataAccess()).GetByMaterialAcademico(id));
            materialAcademico.PersonasDelegado.AddRange((new PersonaDataAccess()).GetByMaterialAcademico(id));
            materialAcademico.PalabrasClaves.AddRange((new PalabraClaveDataAccess()).GetByMaterialAcademico(id));
            materialAcademico.Autorias.AddRange((new AutoriaDataAccess()).GetByMaterialAcademico(id));
            materialAcademico.Autores.AddRange((from A in materialAcademico.Autorias
                                                where A.IdMencion.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.ID_MENCION_AUTOR))
                                                || A.IdMencion.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.ID_MENCION_COAUTOR))
                                                select string.Format("{0} {1} {2}", A.Nombre, A.SegundoNombre, A.Apellido)).Cast<string>().ToList());

            DataSet _ds = db.ExecuteDataSet("MaterialRelacion_Get_sp", id);
            foreach (DataRow _row in _ds.Tables[0].Rows)
                materialAcademico.MaterialRelacionado.Add(MaterialRelacionado.NuevoMaterial(_row["id_MaterialAcademicoPrincipal"],
                                                                                            _row["id_materialAcademicoRelacion"],
                                                                                            _row["TipoMaterial"],
                                                                                            _row["Codigo"],
                                                                                            _row["Titulo"]));


            return materialAcademico;
        }

        /// <summary>
        /// Retorno los materiales academicos con el mismo número de versión
        /// </summary>
        /// <param name="idMaterialAcademico"></param>
        /// <returns></returns>
        public List<MaterialAcademico> GetVersiones(int idMaterialAcademico)
        {
            List<MaterialAcademico> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("MaterialAcademicoVersion_Sel_sp", idMaterialAcademico))
            {
                objects = (List<MaterialAcademico>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as MaterialAcademico.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<MaterialAcademico> List()
        {
            ICollection<MaterialAcademico> objects;
            Database db = DatabaseFactory.CreateDatabase();

            using (IDataReader reader = db.ExecuteReader("MaterialAcademico_Sel_sp"))
            {
                objects = this._adapter.Execute(reader, _mappings);
            }
            return objects;

        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialAcademico.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialAcademico> GetList()
        {
            List<MaterialAcademico> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("MaterialAcademico_Sel_sp"))
            {
                objects = (List<MaterialAcademico>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialAcademico.
        ///  e inserta un item especifico
        /// </summary>
        /// <param name="value">Valor del item a insertar</param>
        /// <param name="text">Texto del item a insertar</param>
        /// <returns>Un objeto List generico.</returns>
        public List<MaterialAcademico> GetList(string value, string text)
        {
            List<MaterialAcademico> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("MaterialAcademico_Sel_sp"))
            {
                objects = (List<MaterialAcademico>)this._adapter.Execute(reader, _mappings);
                this.AddItem(objects, typeof(MaterialAcademico), value, text);
            }
            return objects;
        }

        /// <summary>
        /// Retorno el dataset con las tablas requeridas para la busqueda
        /// </summary>
        /// <returns></returns>
        public DataSet GetBuscarMaterial(int idMencionAutor,
                                        string buscar,
                                        int? idEstado,
                                        int actividad,
                                        int contratoCesion,
                                        int resguardoTitulo,
                                        int resguardoObra,
                                        int idAreaAcademica,
                                        int idTipoMaterial,
                                        int idOrigen,
                                        int idIdioma,
                                        int idIndustria,
                                        int idPersonaAutor,
                                        bool buscarSoloTitulo,
                                        bool isIngles,
                                        bool solo_Teaching_Note,
                                        int idTeachingNote,
                                        bool isDestacado,
                                        bool isNovedad,
                                        bool visualizaEstadoNoFinales,
                                        int idPersonaLogon,
                                        bool isPublishing)
        {
            DataSet _ds = new DataSet(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            _ds = db.ExecuteDataSet("MaterialAcademico_Refinado_Sel_sp", idMencionAutor, buscar, idEstado, actividad, contratoCesion, resguardoTitulo, resguardoObra, idAreaAcademica, idTipoMaterial, idOrigen, idIdioma, idIndustria, idPersonaAutor, buscarSoloTitulo, isIngles, solo_Teaching_Note, idTeachingNote, isDestacado, isNovedad, visualizaEstadoNoFinales, idPersonaLogon, isPublishing);
            return (_ds);
        }

        /// <summary>
        /// Retorno los materiales relacionados a un id principal para sharePoint
        /// </summary>
        /// <param name="idTeachingNote"></param>
        /// <param name="isIngles"></param>
        /// <param name="idMencionAutor"></param>
        /// <param name="idMaterialPadre"></param>
        /// <param name="idEstado"></param>
        /// <param name="activo"></param>
        /// <returns></returns>
        public DataSet GetMaterialesRelacionadosSharePoint(object idTeachingNote, object isIngles, object idMencionAutor, object idMaterialPadre, object idEstado, object activo)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return db.ExecuteDataSet("SharePointMaterialesRelecionados_Get_sp", idTeachingNote, isIngles, idMencionAutor, idMaterialPadre, idEstado, activo);
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as MaterialAcademico.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            DataSet ds = new DataSet(this.ToString());
            Database db = DatabaseFactory.CreateDatabase();
            ds = db.ExecuteDataSet("MaterialAcademico_Sel_sp");
            return (ds);
        }

        /// <summary>
        /// Inserta un objeto <see cref="MaterialAcademico"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialAcademico">El objeto <see cref="MaterialAcademico"/> a insertar.</param>
        public void Insert(MaterialAcademico materialAcademico)
        {
            if (materialAcademico == null)
                throw new ArgumentException(this.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            DataTable _dt = db.ExecuteDataSet("MaterialAcademico_Ins_sp", materialAcademico.NumeroMaterial,
                                                                            materialAcademico.Version,
                                                                            materialAcademico.Codigo,
                                                                            materialAcademico.Titulo,
                                                                            materialAcademico.Abstract,
                                                                            materialAcademico.ISBN,
                                                                            materialAcademico.EmpresaProtagonista,
                                                                            materialAcademico.LinkRelacionado,
                                                                            materialAcademico.NroPaginas,
                                                                            materialAcademico.TiempoProcesoPublicacion,
                                                                            materialAcademico.Alfabetizacion,
                                                                            materialAcademico.Documento,
                                                                            materialAcademico.DocumentoPDF,
                                                                            materialAcademico.FechaCambioEstado,
                                                                            materialAcademico.FechaCatalogacionCopyright,
                                                                            materialAcademico.FechaCreacion,
                                                                            materialAcademico.FechaEscritura,
                                                                            materialAcademico.FechaImpresionACES,
                                                                            materialAcademico.FechaOcurrencia,
                                                                            materialAcademico.FechaRevisionActualizacion,
                                                                            materialAcademico.FechaUltimaModificacion,
                                                                            materialAcademico.IdCantidadEmpleados,
                                                                            materialAcademico.IdCiudad,
                                                                            materialAcademico.IdFacturacionAnual,
                                                                            materialAcademico.IdFuenteContexto,
                                                                            materialAcademico.IdIdioma,
                                                                            materialAcademico.IdIndustria,
                                                                            materialAcademico.IdOrigen,
                                                                            materialAcademico.IdPais,
                                                                            materialAcademico.IdPersonaCreacion,
                                                                            materialAcademico.IdPersonaUltimaModificacion,
                                                                            materialAcademico.IdRegion,
                                                                            materialAcademico.IdTipoMaterial,
                                                                            materialAcademico.IdTipoTituloAplicacion,
                                                                            materialAcademico.Activo,
                                                                            materialAcademico.AutorizacionEmpresaPI,
                                                                            materialAcademico.AutorizacionEmpresaProfesor,
                                                                            materialAcademico.AutorizacionUsoPI,
                                                                            materialAcademico.AutorizacionUsoProf,
                                                                            materialAcademico.MaterialProvisorio,
                                                                            materialAcademico.ResguardoObra,
                                                                            materialAcademico.ResguardoTitulo,
                                                                            materialAcademico.TieneConvenio,
                                                                            materialAcademico.Observaciones,
                                                                            materialAcademico.Catalogacion,
                                                                            materialAcademico.FechaVto,
                                                                            materialAcademico.SincronismoOk,
                                                                            materialAcademico.PaginaDesde,
                                                                            materialAcademico.PaginaHasta,
                                                                            materialAcademico.DocumentoNombre,
                                                                            materialAcademico.DocumentoExtension,
                                                                            materialAcademico.DocumentoFechaUpload,
                                                                            materialAcademico.DocumentoTamano,
                                                                            materialAcademico.Id_Persona_Upload,
                                                                            materialAcademico.IsVersionAnterior,
                                                                            materialAcademico.RegeneraDoc,
                                                                            materialAcademico.Foto,
                                                                            materialAcademico.FotoExtension,
                                                                            materialAcademico.URL,
                                                                            materialAcademico.IsDestacado,
                                                                            materialAcademico.IsNovedad,
                                                                            materialAcademico.ExcluirNovedad,
                                                                            materialAcademico.FechaLlegadaPubManual,
                                                                            materialAcademico.FechaLlegadaRegManual,
                                                                            materialAcademico.Comercializable).Tables[0];
            foreach (DataRow _r in _dt.Rows)
            {
                materialAcademico.Id = int.Parse(_r[0].ToString());
                materialAcademico.Ts = Get(materialAcademico.Id).Ts;
            }

        }

        /// <summary>
        /// Actualiza un objeto <see cref="MaterialAcademico"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialAcademico">El objeto <see cref="MaterialAcademico"/> a actualizar.</param>
        public int Update(MaterialAcademico materialAcademico)
        {
            if (materialAcademico == null)
                throw new ArgumentException(this.ToString());

            DataTable _dt = new DataTable();
            Database db = DatabaseFactory.CreateDatabase();
            _dt = db.ExecuteDataSet("MaterialAcademico_Upd_sp", materialAcademico.Id,
                                                                   materialAcademico.NumeroMaterial,
                                                                   materialAcademico.Version,
                                                                   materialAcademico.Codigo,
                                                                   materialAcademico.Titulo,
                                                                   materialAcademico.Abstract,
                                                                   materialAcademico.ISBN,
                                                                   materialAcademico.EmpresaProtagonista,
                                                                   materialAcademico.LinkRelacionado,
                                                                   materialAcademico.NroPaginas,
                                                                   materialAcademico.TiempoProcesoPublicacion,
                                                                   materialAcademico.Alfabetizacion,
                                                                   materialAcademico.Documento,
                                                                   materialAcademico.DocumentoPDF,
                                                                   materialAcademico.FechaCambioEstado,
                                                                   materialAcademico.FechaCatalogacionCopyright,
                                                                   materialAcademico.FechaCreacion,
                                                                   materialAcademico.FechaEscritura,
                                                                   materialAcademico.FechaImpresionACES,
                                                                   materialAcademico.FechaOcurrencia,
                                                                   materialAcademico.FechaRevisionActualizacion,
                                                                   materialAcademico.FechaUltimaModificacion,
                                                                   materialAcademico.IdCantidadEmpleados,
                                                                   materialAcademico.IdCiudad,
                                                                   materialAcademico.IdFacturacionAnual,
                                                                   materialAcademico.IdFuenteContexto,
                                                                   materialAcademico.IdIdioma,
                                                                   materialAcademico.IdIndustria,
                                                                   materialAcademico.IdOrigen,
                                                                   materialAcademico.IdPais,
                                                                   materialAcademico.IdPersonaCreacion,
                                                                   materialAcademico.IdPersonaUltimaModificacion,
                                                                   materialAcademico.IdRegion,
                                                                   materialAcademico.IdTipoMaterial,
                                                                   materialAcademico.IdTipoTituloAplicacion,
                                                                   materialAcademico.Activo,
                                                                   materialAcademico.AutorizacionEmpresaPI,
                                                                   materialAcademico.AutorizacionEmpresaProfesor,
                                                                   materialAcademico.AutorizacionUsoPI,
                                                                   materialAcademico.AutorizacionUsoProf,
                                                                   materialAcademico.MaterialProvisorio,
                                                                   materialAcademico.ResguardoObra,
                                                                   materialAcademico.ResguardoTitulo,
                                                                   materialAcademico.TieneConvenio,
                                                                   materialAcademico.Observaciones,
                                                                   materialAcademico.Catalogacion,
                                                                   materialAcademico.FechaVto,
                                                                   materialAcademico.SincronismoOk,
                                                                   materialAcademico.PaginaDesde,
                                                                   materialAcademico.PaginaHasta,
                                                                   materialAcademico.DocumentoNombre,
                                                                   materialAcademico.DocumentoExtension,
                                                                   materialAcademico.DocumentoFechaUpload,
                                                                   materialAcademico.DocumentoTamano,
                                                                   materialAcademico.Id_Persona_Upload,
                                                                   materialAcademico.IsVersionAnterior,
                                                                   materialAcademico.RegeneraDoc,
                                                                   materialAcademico.Foto,
                                                                   materialAcademico.FotoExtension,
                                                                   materialAcademico.URL,
                                                                   materialAcademico.IsDestacado,
                                                                   materialAcademico.IsNovedad,
                                                                   materialAcademico.ExcluirNovedad,
                                                                   false, materialAcademico.Ts).Tables[0];

            if (_dt.Rows.Count > 0)
            {
                System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                materialAcademico.Ts = encoding.GetBytes(_dt.Rows[0][0].ToString());
            }

            return materialAcademico.Id;

        }

        /// <summary>
        /// Actualiza un objeto <see cref="MaterialAcademico"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialAcademico">El objeto <see cref="MaterialAcademico"/> a actualizar.</param>
        public int Update(MaterialAcademico materialAcademico, bool actualizarFechaPDF)
        {
            try
            {
                if (materialAcademico == null)
                    throw new ArgumentException(this.ToString());
                Database db = DatabaseFactory.CreateDatabase();
                DataTable _dt = new DataTable();
                _dt = db.ExecuteDataSet("MaterialAcademico_Upd_sp", materialAcademico.Id,
                                                                       materialAcademico.NumeroMaterial,
                                                                       materialAcademico.Version,
                                                                       materialAcademico.Codigo,
                                                                       materialAcademico.Titulo,
                                                                       materialAcademico.Abstract,
                                                                       materialAcademico.ISBN,
                                                                       materialAcademico.EmpresaProtagonista,
                                                                       materialAcademico.LinkRelacionado,
                                                                       materialAcademico.NroPaginas,
                                                                       materialAcademico.TiempoProcesoPublicacion,
                                                                       materialAcademico.Alfabetizacion,
                                                                       materialAcademico.Documento,
                                                                       materialAcademico.DocumentoPDF,
                                                                       materialAcademico.FechaCambioEstado,
                                                                       materialAcademico.FechaCatalogacionCopyright,
                                                                       materialAcademico.FechaCreacion,
                                                                       materialAcademico.FechaEscritura,
                                                                       materialAcademico.FechaImpresionACES,
                                                                       materialAcademico.FechaOcurrencia,
                                                                       materialAcademico.FechaRevisionActualizacion,
                                                                       materialAcademico.FechaUltimaModificacion,
                                                                       materialAcademico.IdCantidadEmpleados,
                                                                       materialAcademico.IdCiudad,
                                                                       materialAcademico.IdFacturacionAnual,
                                                                       materialAcademico.IdFuenteContexto,
                                                                       materialAcademico.IdIdioma,
                                                                       materialAcademico.IdIndustria,
                                                                       materialAcademico.IdOrigen,
                                                                       materialAcademico.IdPais,
                                                                       materialAcademico.IdPersonaCreacion,
                                                                       materialAcademico.IdPersonaUltimaModificacion,
                                                                       materialAcademico.IdRegion,
                                                                       materialAcademico.IdTipoMaterial,
                                                                       materialAcademico.IdTipoTituloAplicacion,
                                                                       materialAcademico.Activo,
                                                                       materialAcademico.AutorizacionEmpresaPI,
                                                                       materialAcademico.AutorizacionEmpresaProfesor,
                                                                       materialAcademico.AutorizacionUsoPI,
                                                                       materialAcademico.AutorizacionUsoProf,
                                                                       materialAcademico.MaterialProvisorio,
                                                                       materialAcademico.ResguardoObra,
                                                                       materialAcademico.ResguardoTitulo,
                                                                       materialAcademico.TieneConvenio,
                                                                       materialAcademico.Observaciones,
                                                                       materialAcademico.Catalogacion,
                                                                       materialAcademico.FechaVto,
                                                                       materialAcademico.SincronismoOk,
                                                                       materialAcademico.PaginaDesde,
                                                                       materialAcademico.PaginaHasta,
                                                                       materialAcademico.DocumentoNombre,
                                                                       materialAcademico.DocumentoExtension,
                                                                       materialAcademico.DocumentoFechaUpload,
                                                                       materialAcademico.DocumentoTamano,
                                                                       materialAcademico.Id_Persona_Upload,
                                                                       materialAcademico.IsVersionAnterior,
                                                                       materialAcademico.RegeneraDoc,
                                                                       materialAcademico.Foto,
                                                                       materialAcademico.FotoExtension,
                                                                       materialAcademico.URL,
                                                                       materialAcademico.IsDestacado,
                                                                       materialAcademico.IsNovedad,
                                                                       materialAcademico.ExcluirNovedad,
                                                                       actualizarFechaPDF, materialAcademico.Ts,
                                                                       materialAcademico.FechaLlegadaPubManual,
                                                                       materialAcademico.FechaLlegadaRegManual,
                                                                       materialAcademico.Comercializable).Tables[0];

                if (_dt.Rows.Count > 0)
                {
                    System.Text.UTF8Encoding encoding = new System.Text.UTF8Encoding();
                    materialAcademico.Ts = encoding.GetBytes(_dt.Rows[0][0].ToString());
                }

                return materialAcademico.Id;
            }
            catch (SqlException sqlEx)
            {
                throw new Exception(sqlEx.Message);
            }
        }

        /// <summary>
        /// Asigno o elimino las areas academicas del material academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        public void SaveAreaAcademica(MaterialAcademico materialAcademico)
        {
            string _strAreasIds = string.Empty;
            foreach (AreaAcademica _ac in materialAcademico.AreasAcademicas)
                _strAreasIds += string.Format("{0},", _ac.Id.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("MaterialAcademico_AreasAcademicas_Ins_sp", materialAcademico.Id, _strAreasIds);

        }

        /// <summary>
        /// Asigna o elimima palabras claves al material academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        public void SavePalabraClave(MaterialAcademico materialAcademico)
        {
            string _strPalabrasIds = string.Empty;
            foreach (PalabraClave _pc in materialAcademico.PalabrasClaves)
                _strPalabrasIds += string.Format("{0},", _pc.Id.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("MaterialAcademico_PalabraClave_Ins_sp", materialAcademico.Id, _strPalabrasIds);
        }

        /// <summary>
        /// Asigno o desasigno los grupos academicos al material academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        public void SaveGrupoAcademico(MaterialAcademico materialAcademico)
        {
            string _strGrupoIds = string.Empty;

            foreach (GrupoAcademico _ga in materialAcademico.GruposAcademicos)
                _strGrupoIds += string.Format("{0},", _ga.Id.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("MaterialAcademico_GrupoAcademico_Ins_sp", materialAcademico.Id, _strGrupoIds);
        }

        /// <summary>
        /// Asigno o desasigno los delegados
        /// </summary>
        /// <param name="materialAcademico"></param>
        public void SaveDelegado(MaterialAcademico materialAcademico)
        {
            string _strDelegadoIds = string.Empty;

            foreach (Persona _p in materialAcademico.PersonasDelegado)
                _strDelegadoIds += string.Format("{0},", _p.Id.ToString());

            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("MaterialAcademico_PersonasDelegados_Ins_sp", materialAcademico.Id, _strDelegadoIds);
        }

        /// <summary>
        /// Retirno el nuevo numero de mateiral sugerido
        /// </summary>
        /// <returns></returns>
        public string NuevoNumeroMaterial()
        {
            Database db = DatabaseFactory.CreateDatabase();
            DataSet _ds = db.ExecuteDataSet("SugerirNumeroMaterial_Sp");

            if (_ds.Tables[0].Rows.Count > 0)
                return _ds.Tables[0].Rows[0][0].ToString().PadLeft(5, char.Parse("0"));

            return "00001";
        }

        /// <summary>
        /// Elimina un objeto <see cref="MaterialAcademico"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El Id del objeto <see cref="MaterialAcademico" /></param>
        public int Delete(int id)
        {
            Database db = DatabaseFactory.CreateDatabase();
            return (db.ExecuteNonQuery("MaterialAcademico_Del_sp", id));
        }
    }
}