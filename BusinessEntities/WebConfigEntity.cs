using System;
using System.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Lumini.BusinessEntities
{
    /// <summary>
    /// Retorna los valores del webconfig
    /// </summary>
    public class WebConfigEntity
    {
        /// <summary>
        /// Retorno el valor del WebConfig según la key indicada
        /// </summary>
        /// <param name="valueKeys"></param>
        /// <returns></returns>
        public static string GetValueByKay(KEYs valueKeys)
        {            
            return ConfigurationSettings.AppSettings[valueKeys.ToString()].ToString();
        }        
    }

    public enum KEYs
    {        
        ACTIVAR_BPM,
        ACTIVAR_BPM_PERSONA,
        ARTICULO_TIPO_MATERIAL_ID,
        BPM_URL,
        CODIGOIAE_CODAREA,        
        CODIGOIAE_IDIOMA,
        CODIGOIAE_MULTIAREAACADEMICA,
        CODIGOIAE_NROCORRELATIVO,
        CODIGOIAE_ORIGEN,
        CODIGOIAE_TIPOMATERIAL,
        COMBO_NO_APLICA,
        COMBO_SELECCIONE,
        COMBO_TODOS,
        COMBO_VACIO,
        DIAS_MATERIAL_PROVISORIO,        
        HEADER_FOOTERS_PATH,
        HEADER_IMAGE_PATH,
        HEADER_IMAGE_PATH2,
        HEADER_FOOTERS_THEMES_PATH,
        HEADER_FOOTERS_ID_AUTOR,
        HEADER_FOOTERS_ID_COAUTOR,
        HEADER_FOOTERS_ID_AGRADECIMIENTOS,
        HEADER_FOOTERS_ID_FUENTE_REAL,
        HEADER_FOOTERS_ID_FUENTE_PUBLICA,
        HEADER_PRIMER_PAGINA_FONT_NAME,
        HEADER_FOOTERS_ID_IDIOMA_INGLES,
        HEADER_PRIMER_PAGINA_FONT_SIZE,
        HEADER_PRIMER_PAGINA_FONT_COLOR,
        ID_MENCION_AUTOR,
        ID_ORIGEN_IAE,
        ID_SEXO_RH_FEMENINO,
        ID_SEXO_RH_MASCULINO,
        ID_PAIS_ARGENTINA,
        IDS_FUENTE_AUTORIZACION_NO_APLICA,
        LIBRO_TIPO_MATERIAL_ID,
        MENSAJE_ADJUNTAR_DOCUMENTO,
        MENSAJE_AGREGAR_MAT_RELACIONADO,
        MENSAJE_ELIMINAR_ELEMENTO,
        MENSAJE_ELIMINAR_ELEMENTO_ERROR_RELACIONES,
        NOMBRE_TIPO_PERSONA,
        PASSWORD_BPM,
        TAMANO_MAX_ARCHIVO_UPLOAD_FOTO,
        TEACHING_NOTE_FUNCION_REFERENTE,
        TEACHING_NOTE_TIPO_MATERIAL_ID,        
        TIPO_CONTENIDO_UPLOAD,
        TIPO_CONTENIDO_UPLOAD_FOTO,
        TXTABSTRACT_MINLENGTH,        
        VALOR_COMBOS_SIN_SELECCION,
        VALOR_POR_DEFECTO_ACTIVO,
        VALOR_POR_DEFECTO_AUTORIZACION_EMPRESA_PI,
        VALOR_POR_DEFECTO_AUTORIZACION_EMPRESA_PROF,
        VALOR_POR_DEFECTO_AUTORIZACION_USO_PI,
        VALOR_POR_DEFECTO_RESGUARDO_OBRA,
        VALOR_POR_DEFECTO_RESGUARDO_TITULO,
        VALOR_POR_DEFECTO_REGION,      
        HEADER_PRIMER_PAGINA_FONT_BOLD,
        ID_TIPO_USUARIO_PROFESOR,
        TOP_NOVEDADES,
        OPN_PATH,
        CONVERTER_PATH,
        PDF_TEMP_PATH,
        FOC_CONFIG_PATH,
        ID_MENCION_COAUTOR,
        URL_FILEOPEN,
        CASO_TIPO_MATERIAL_ID,
        NOTA_TECNICA_TIPO_MATERIAL_ID,
        PDF_ORIGINAL,
        MATERIAL_ORIGEN_ENVIO,
        PUBLISHING_EDITORIAL,
        PUBLISHING_IMPRESOEN,
        PUBLISHING_AUTORIZACION,
        PUBLISHING_ISBN,
        IAE_EDITORIAL,
        IAE_IMPRESOEN,
        IAE_AUTORIZACION
    }
    
}
