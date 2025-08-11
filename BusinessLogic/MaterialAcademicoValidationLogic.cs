using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using Lumini;
using Lumini.BusinessEntities;


namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Contiene las validacion de MatarialAcademico
    /// </summary>
    public class MaterialAcademicoValidationLogic : BusinessLogicComponent
    {
        MaterialAcademico _maEntity = new MaterialAcademico();
        static List<string> tiposContenidoNombres = new List<string>();
        static List<string> tiposContenidoImagenes = new List<string>();
        static List<string> idsFuenteContextoAutorizEmp = new List<string>();
        static List<string> tiposContenidoFotos = new List<string>();

        /// <summary>
        /// Aplica las reglas de validación antes de enviar los datos a la base
        /// </summary>
        /// <param name="objects"></param>
        public void ValidatinLogic(MaterialAcademico objects)
        {
            if (objects.Version < 2)
            {
                var _result = from m in (new MaterialAcademicoManager()).GetList()
                              where m.Codigo.ToUpper().Equals(objects.Codigo.ToUpper())
                              select m;

                if (_result.Count() > 0)
                {
                    Exception _newEx = new Exception("Ya existe un material con el código ingresado.");
                    _newEx.Source = "Lumini";
                    throw _newEx;
                }
            }
            _maEntity = objects;
        }

        /// <summary>
        /// devuelve el indice de la lista donde se encuentra el tipo de contenido pasado como parámetro
        /// </summary>
        /// <param name="tipoContenido"></param>
        /// <returns></returns>
        private static int? ObtenerIndiceTipoContenido(string tipoContenido)
        {
            if (tipoContenido == null || tipoContenido.Equals(string.Empty))
                return null;

            if (tipoContenido.Equals("application/octet-stream"))
            {
                Exception _ex = new Exception("El documento se encuentra abierto. Debe cerrarlo para poderlo adjuntar.");
                _ex.Source = "Lumini";
                throw _ex;
            }

            int? indice = null;
            bool encontre = false;
            if (tiposContenidoNombres.Count == 0)
                CargarListaTiposContenido();
            if (tiposContenidoNombres.Count > 0)
            {
                int i = -1;
                while (!encontre && i < tiposContenidoNombres.Count - 1)
                {
                    i++;
                    encontre = tiposContenidoNombres[i].Equals(tipoContenido);
                }
                if (encontre)
                    indice = i;
            }
            return indice;
        }

        /// <summary>
        /// Este método me devuelve true si el tipo de contenido pasado como parametro esta permitido subirse
        /// </summary>
        /// <param name="tipoContenido"></param>
        /// <returns></returns>
        public static bool TipoContenidoEsValido(string tipoContenido)
        {
            return ObtenerIndiceTipoContenido(tipoContenido) != null;
        }

        /// <summary>
        /// Devuelve el nombre de la imagen en la carpeta Imagenes correspondiente al tipo de contenido
        /// </summary>
        /// <param name="tipoContenido"></param>
        /// <returns></returns>
        public static string TipoContenidoImagen(string tipoContenido)
        {
            string nombreImagen = string.Empty;

            try
            {

                if (tipoContenido == null)
                    return nombreImagen;

                int? indiceTipoContenido = ObtenerIndiceTipoContenido(tipoContenido);
                if (indiceTipoContenido != null)
                    nombreImagen = tiposContenidoImagenes[(int)indiceTipoContenido];
                return nombreImagen;
            }
            catch (Exception ex)
            {
                BusinessLogic.Log.logManager.LogError(string.Format("{0} <br/> {1}", ex.Message), Lumini.BusinessLogic.Enumeraciones.Procesos.Consulta, Lumini.BusinessLogic.Enumeraciones.Modulos.MaterialAcademico);
            }
            finally
            {               
            }

            return string.Empty;

        }

        /// <summary>
        /// Carga la lista de tipos de contenido de los archivos que se suben, indicada en el config
        /// </summary>
        private static void CargarListaTiposContenido()
        {
            tiposContenidoNombres = new List<string>();
            tiposContenidoImagenes = new List<string>();
            string[] valoresTipoContenido = WebConfigEntity.GetValueByKay(KEYs.TIPO_CONTENIDO_UPLOAD).Split('|');
            for (int i = 0; i < valoresTipoContenido.Length; i++)
            {
                string[] valores = valoresTipoContenido[i].Split(',');
                if (valores.Length == 2)
                {
                    tiposContenidoNombres.Add(valores[0]);
                    tiposContenidoImagenes.Add(valores[1]);
                }
            }
        }


        /// <summary>
        /// Acá compara el documento subido con el que está en la base.
        /// Si es igual
        /// </summary>
        /// <param name="objects"></param>
        public void valSubidaDocumento(MaterialAcademico objects)
        {
            //validar tipo de archivo (siempre)
            _maEntity = objects;
            if (_maEntity.Id != 0)
            {
                MaterialAcademico materialAnterior = (new MaterialAcademicoManager()).Get(_maEntity.Id);
                if (materialAnterior.DocumentoNombre != _maEntity.DocumentoNombre)
                {
                    throw new Exception("El archivo que se está cargando no tiene el mismo nombre al anterior");
                }
            }
        }


        /// <summary>
        /// Valido si el Tipo de material requerie documento que el mismo este asociado 
        /// </summary>
        void valDocumentoRequerido()
        {
            if ((new TipoMaterialManager()).RequerieDocumento(_maEntity.IdTipoMaterial))
            {
                if (_maEntity.Documento == null)
                {
                    Exception _myEx = new Exception("El Material Académico Requeire Documento");
                    _myEx.Source = "ValidationLogic Material Académico Linea 36";
                    throw _myEx;

                }
            }
        }

        /// <summary>
        /// devuelve el indice de la lista donde se encuentra el id de fuente de contexto pasado como parámetro
        /// </summary>
        /// <param name="fuenteContexto"></param>
        /// <returns></returns>
        public static int? ObtenerIndiceFuenteContextoAutorizEmp(string fuenteContexto)
        {
            int? indice = null;
            bool encontre = false;
            if (idsFuenteContextoAutorizEmp.Count == 0)
                CargarListaIdsFuenteContextoAutorizEmp();
            if (idsFuenteContextoAutorizEmp.Count > 0)
            {
                int i = -1;
                while (!encontre && i < idsFuenteContextoAutorizEmp.Count - 1)
                {
                    i++;
                    encontre = idsFuenteContextoAutorizEmp[i].Equals(fuenteContexto);
                }
                if (encontre)
                    indice = i;
            }
            return indice;
        }

        /// <summary>
        /// Carga la lista de ids de fuente de contexto que setean los campos autorizacion de empresa y pi, indicada en el config
        /// </summary>
        private static void CargarListaIdsFuenteContextoAutorizEmp()
        {
            idsFuenteContextoAutorizEmp = new List<string>();
            string[] valoresIds = WebConfigEntity.GetValueByKay(KEYs.IDS_FUENTE_AUTORIZACION_NO_APLICA).Split(',');
            for (int i = 0; i < valoresIds.Length; i++)
                idsFuenteContextoAutorizEmp.Add(valoresIds[i]);
        }

        /// <summary>
        /// Este método me devuelve true si el tipo de contenido de la foto pasado como parametro esta permitido subirse
        /// </summary>
        /// <param name="tipoContenido"></param>
        /// <returns></returns>
        public static bool TipoContenidoFotoEsValido(string tipoContenidoFoto)
        {
            return ObtenerIndiceTipoContenidoFoto(tipoContenidoFoto) != null;
        }

        /// <summary>
        /// devuelve el indice de la lista donde se encuentran los tipos de contenidos de las fotos
        /// </summary>
        /// <param name="fuenteContexto"></param>
        /// <returns></returns>
        public static int? ObtenerIndiceTipoContenidoFoto(string tipoContenidoFoto)
        {
            if (tipoContenidoFoto == null || tipoContenidoFoto.Equals(string.Empty))
                return null;
            int? indice = null;
            bool encontre = false;
            if (tiposContenidoFotos.Count == 0)
                CargarListaTiposContenidoFoto();
            if (tiposContenidoFotos.Count > 0)
            {
                int i = -1;
                while (!encontre && i < tiposContenidoFotos.Count - 1)
                {
                    i++;
                    encontre = tiposContenidoFotos[i].Equals(tipoContenidoFoto);
                }
                if (encontre)
                    indice = i;
            }
            return indice;
        }

        /// <summary>
        /// Carga la lista de tipos de contenido de las fotos que se suben
        /// </summary>
        private static void CargarListaTiposContenidoFoto()
        {
            tiposContenidoFotos = new List<string>();
            string[] valores = WebConfigEntity.GetValueByKay(KEYs.TIPO_CONTENIDO_UPLOAD_FOTO).Split(',');
            for (int i = 0; i < valores.Length; i++)
                tiposContenidoFotos.Add(valores[i]);
        }

        public static bool PermiteTamanoFoto(int cantBytes)
        {
            return cantBytes <= Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.TAMANO_MAX_ARCHIVO_UPLOAD_FOTO));
        }

    }
}
