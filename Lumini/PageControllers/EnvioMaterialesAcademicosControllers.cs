using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.BusinessLogic.Enumeraciones;
using System.Web.UI.WebControls;
using System.IO;
using Telerik.Web.UI;

namespace Lumini.PageControllers
{
    public class EnvioMaterialesAcademicosControllers : PaginaAbstracta
    {
        internal static List<MaterialAcademico> MaterialesSeleccionados
        {
            get { return (HttpContext.Current.Session["materialesSeleccionados"] != null) ? ((List<MaterialAcademico>)HttpContext.Current.Session["materialesSeleccionados"]) : (new List<MaterialAcademico>()); }
            set { HttpContext.Current.Session.Add("materialesSeleccionados", value); }
        }

        private List<UsuarioCPGD> UsuariosCPGD
        {
            get { return (Session["usuariosCPGD"] != null) ? ((List<UsuarioCPGD>)Session["usuariosCPGD"]) : (new List<UsuarioCPGD>()); }
            set { Session.Add("usuariosCPGD", value); }
        }

        private List<DRM_Manual_Documentos> DrmDocumentos
        {
            get { return (Session["drmdoc"] != null) ? ((List<DRM_Manual_Documentos>)Session["drmdoc"]) : (new List<DRM_Manual_Documentos>()); }
            set { Session.Add("drmdoc", value); }
        }

        internal void Save(DateTime FechaCaducuidad, int Copias, int Aperturas)
        {
            //Persiste los DRM Manual Documentos
            foreach (DRM_Manual_Documentos _ddEntity in DrmDocumentos)
                (new Lumini.BusinessLogic.DrmManualManager()).insert(_ddEntity);

            //Persiste los datos de los usuarios
            List<DRM> _lDrm = new List<DRM>();
            foreach (UsuarioCPGD _uEntity in UsuariosCPGD)
            {
                (new UsuarioCPGDManager()).Insert(_uEntity);
                //Genero los drm para los documentos Adjuntos
                string _password = (new DrmManager()).GenerarPassword(_uEntity.Login);
                foreach (DRM_Manual_Documentos _ddEntity in DrmDocumentos)
                {
                    DRM _new = new DRM();
                    _new.CantidadAperturasPermitidas = Aperturas;
                    _new.CantidadAperturasRealizadas = 0;
                    _new.CantidadCopiasPermitidas = Copias;
                    _new.CantidadCopiasRealizadas = 0;
                    _new.DrmPassword = _password;
                    _new.UsuarioLogin = _uEntity.Email;
                    _new.Estado = EnumEstadoPedido.Envio_Manual.ToString();
                    _new.FechaLimite = FechaCaducuidad;
                    _new.IdDrmManual = _ddEntity.Id;
                    _new.idUsuarioCGPD = _uEntity.id;
                    _new.PermitirGrabar = false;
                    _new.IP_ultimoAcceso = string.Empty;
                    (new DrmManager()).Insert(_new);
                }
                
                foreach (MaterialAcademico _maEntity in MaterialesSeleccionados) 
                {
                    DRM _new = new DRM();
                    _new.CantidadAperturasPermitidas = Aperturas;
                    _new.CantidadAperturasRealizadas = 0;
                    _new.CantidadCopiasPermitidas = (_maEntity.Cantidad>0)?_maEntity.Cantidad:Copias;
                    _new.CantidadCopiasRealizadas = 0;
                    _new.DrmPassword = _password;
                    _new.Estado = EnumEstadoPedido.Envio_Manual.ToString();
                    _new.FechaLimite = FechaCaducuidad;
                    _new.IdDrmManual = 0;
                    _new.idUsuarioCGPD = _uEntity.id;
                    _new.idMaterialAcademico = _maEntity.Id;
                    _new.PermitirGrabar = false;
                    _new.IP_ultimoAcceso = string.Empty;
                    (new DrmManager()).Insert(_new);
                }
            }
        }

        /// <summary>
        /// Elimina todos los objecto de memoria
        /// </summary>
        internal void _ClearObject()
        {
            DrmDocumentos = new List<DRM_Manual_Documentos>();
            UsuariosCPGD = new List<UsuarioCPGD>();
            MaterialesSeleccionados = new List<MaterialAcademico>();
        }

        #region Materiales Academicos

        /// <summary>
        /// Agrega los materiales academicos seleccionados
        /// </summary>
        internal static void _ImportarMaterialAcademicoSeleccionados()
        {
            if (HttpContext.Current.Session["drmmanual"] != null)
            {
                if (MaterialesSeleccionados.Count == 0)
                    MaterialesSeleccionados = new List<MaterialAcademico>();

                foreach (int _i in ((List<int>)HttpContext.Current.Session["drmmanual"]))
                {
                    var _add = from ma in MaterialesSeleccionados
                               where ma.Id == _i
                               select ma;
                    if (_add.Count() == 0)
                        MaterialesSeleccionados.Add((new MaterialAcademicoManager()).Get(_i));
                }

                HttpContext.Current.Session.Remove("drmmanual");
            }
        }

        /// <summary>
        /// Carga la grilla materiales academicos
        /// </summary>
        /// <param name="grdMaterialesAcademicos"></param>
        internal void CargarListaMaterialesAcademicos(object grdMaterialesAcademicos)
        {
            GridView _oGrid = ((GridView)grdMaterialesAcademicos);
            _oGrid.DataSource = MaterialesSeleccionados;
            _oGrid.DataBind();
        }

        #endregion

        #region Adjuntar Archivos

        /// <summary>
        /// Agrega el archivo adjunto a la lista
        /// </summary>
        /// <param name="grdAdjunto"></param>
        /// <param name="upFile"></param>
        internal void _importarAdjunto(object grdAdjunto, Telerik.Web.UI.FileUploadedEventArgs e)
        {
            if (DrmDocumentos.Count == 0)
                DrmDocumentos = new List<DRM_Manual_Documentos>();

                Stream s = e.File.InputStream;
                

                byte[] FileBytes = new byte[e.File.InputStream.Length];
                e.File.InputStream.Read(FileBytes, 0, FileBytes.Length);

                DRM_Manual_Documentos _newObj = new DRM_Manual_Documentos();
                _newObj.Documento = FileBytes;
                _newObj.FechaCreacion = DateTime.Now;
                _newObj.Descripcion = e.File.FileName;
                _newObj.Id = 0;

                var _r1 = from _d in DrmDocumentos
                          where _d.Descripcion == _newObj.Descripcion
                          select _d;

                if (_r1.Count() > 0)
                    DrmDocumentos.Remove(_r1.ElementAt(0));

                DrmDocumentos.Add(_newObj);
                CargarGrillaAdjuntos(grdAdjunto);
        }

        internal void eliminarAdjunto(object grdAdjunto, int indice)
        {
            DrmDocumentos.RemoveAt(indice);
            CargarGrillaAdjuntos(grdAdjunto);
        }

        /// <summary>
        /// Carga la grilla con los archivos adjuntos
        /// </summary>
        /// <param name="grdAdjunto"></param>
        internal void CargarGrillaAdjuntos(object grdAdjunto)
        {
            GridView _oGrid = ((GridView)grdAdjunto);
            _oGrid.DataSource = DrmDocumentos;
            _oGrid.DataBind();
        }

        #endregion

        #region Usuarios

        /// <summary>
        /// Importa los datos del archivo de excel
        /// </summary>
        /// <param name="grdUser"></param>
        /// <param name="upFile"></param>
        internal void _ImportarUsuarios(object grdUser, object upFile)
        {
            FileUpload _oXls = ((FileUpload)upFile);
            if (!_oXls.FileName.Contains(".xls"))
            {
                Exception _newEx = new Exception("Solo se permiten archivos xls");
                _newEx.Source = "Lumini";
                throw _newEx;
            }
            string _fileName = string.Format("{0}{1}.xls", ConfigurationSettings.AppSettings["TEMP_XLS"], Guid.NewGuid().ToString());
            byte[] document = _oXls.FileBytes;
            //Creo el Documento en disco
            byte[] bits = new byte[document.Length];
            bits = ((byte[])document);

            FileStream f = new FileStream(_fileName, FileMode.Create, FileAccess.ReadWrite);
            f.Write(bits, 0, Convert.ToInt32(bits.Length));
            f.Close();

            UsuariosCPGD = (new UsuarioCPGDManager()).GetByExcel(_fileName);
            CargarGrillaUsuarios(grdUser);

        }

        /// <summary>
        /// Carga la grilla Usuarios
        /// </summary>
        /// <param name="grdUser"></param>
        internal void CargarGrillaUsuarios(object grdUser)
        {
            GridView _oGrid = ((GridView)grdUser);
            _oGrid.DataSource = UsuariosCPGD;
            _oGrid.DataBind();
        }

        #endregion
    }
}
