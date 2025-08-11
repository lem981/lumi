using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic;
using Lumini.Interop.Exceptions;

namespace Lumini.Interop
{
    public class Mapping
    {
        static MaterialAcademico _entity;
        static bool _isPublica;
        static bool _isReal;

        #region Keys
        private static readonly string IdFuenteReal = WebConfigEntity.GetValueByKay(KEYs.HEADER_FOOTERS_ID_FUENTE_REAL);
        private static readonly string IdFuentePublica = WebConfigEntity.GetValueByKay(KEYs.HEADER_FOOTERS_ID_FUENTE_PUBLICA);
        private static readonly string ThemePath = WebConfigEntity.GetValueByKay(KEYs.HEADER_FOOTERS_THEMES_PATH);
        private static readonly string IdAutor = WebConfigEntity.GetValueByKay(KEYs.HEADER_FOOTERS_ID_AUTOR);
        private static readonly string IdCoAutor = WebConfigEntity.GetValueByKay(KEYs.HEADER_FOOTERS_ID_COAUTOR);
        private static readonly string IdAgradecimientos = WebConfigEntity.GetValueByKay(KEYs.HEADER_FOOTERS_ID_AGRADECIMIENTOS);
        #endregion

        public static void MappingFooters(MaterialAcademico entity, out string footersText)
        {
            _entity = entity;
            _isPublica = false;
            _isReal = false;

            //[FCOPY][EDITORIAL][TIPOMATERIAL][FECHAESCRITURA][AUTORES][COAUTOR][AGRADECIMIENTO]
            //[FUENTE][IMPRESOEN][ANIOMESIMPRESION][AUTORIZACION]

            if (_entity.IdFuenteContexto.ToString().Equals(IdFuenteReal))
                _isReal = true;
            else if (_entity.IdFuenteContexto.ToString().Equals(IdFuentePublica))
                _isPublica = true;

            var buffer = GetBufferFromDocument(_entity.IdIdioma);
            var autores = Autores(IdAutor, string.Empty, _entity.IdIdioma);
            var coAutor = Autores(IdCoAutor, GetColaboration(_entity.IdIdioma), _entity.IdIdioma);
            var thankTheAssistance = ThankTheAssistance(_entity.IdIdioma);
            var agradecimiento = ((string.IsNullOrEmpty(thankTheAssistance)) ? string.Empty : Autores(IdAgradecimientos, thankTheAssistance, _entity.IdIdioma));
            var esIsbnPublishing = EsIsbnPublishing(_entity.ISBN);
            var footer = string.Format("\n{0}{1}", buffer.ReadLine(), buffer.ReadToEnd());

            footer = footer.Replace("[CR]", "©")
                .Replace("[FCOPY]", Fcopy())
                .Replace("[EDITORIAL]", GetEditorial(esIsbnPublishing))
                .Replace("[TIPOMATERIAL]", TipoMaterial(_entity.IdIdioma))
                .Replace("[PREPARA]", Preparada())
                .Replace("[FECHACOMPLETA]", FechaEscrituraCompleta())
                .Replace("[ELLOS]", Ellos(_entity.IdIdioma))
                .Replace("[ES]", Es(_entity.IdIdioma))
                .Replace("[AUTORES]", autores)
                .Replace("[COAUTOR]", coAutor)
                .Replace("[AGRADECIMIENTO]", agradecimiento)
                .Replace("[FUENTE]", Fuente(_entity.IdIdioma))
                .Replace("[IMPRESOEN]", GetImpresoEn(esIsbnPublishing))
                .Replace("[ANIOMESIMPRESION]", FechaImpresionAnioMes(_entity.IdIdioma))
                .Replace("[AUTORIZACION]", GetAutorizacion(esIsbnPublishing))
                .Replace("   ", " ").Replace("  ", " ");

            footersText = footer.TrimStart();

            buffer.Close();
        }

        #region Métodos Privados

        private static StreamReader GetBufferFromDocument(int idIdioma)
        {
            var footersDocumentName = string.Empty;

            switch (idIdioma)
            {
                case 1:
                    footersDocumentName = _isPublica ? "Footers_EspanolP.txt" : "Footers_Espanol.txt";
                    break;
                case 2:
                    footersDocumentName = _isPublica ? "Footers_InglesP.txt" : "Footers_Ingles.txt";
                    break;
                case 3:
                    footersDocumentName = _isPublica ? "Footers_PortuguesP.txt" : "Footers_Portugues.txt";
                    break;
            }

            var filePath = string.Format("{0}{1}", ThemePath, footersDocumentName);
            var buffer = new StreamReader(filePath);

            return buffer;
        }

        /// <summary>
        /// Get FCOPY DATA
        /// </summary>
        /// <returns></returns>
        private static string Fcopy()
        {
            return _entity.FechaCatalogacionCopyright == null ? string.Empty : _entity.FechaCatalogacionCopyright.Value.Year + string.Empty;
        }

        /// <summary>
        /// Get TIPOMATERIAL DATA
        /// </summary>
        /// <returns></returns>
        private static string TipoMaterial(int idIdioma)
        {
            switch (idIdioma)
            {
                case 1:
                    return (new TipoMaterialManager()).Get(_entity.IdTipoMaterial).Descripcion;
                case 2:
                    return (new TipoMaterialManager()).Get(_entity.IdTipoMaterial).DescripcionIngles;
                case 3:
                    return (new TipoMaterialManager()).Get(_entity.IdTipoMaterial).DescripcionPortugues;
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Retorno la acción correspondiente al genero
        /// </summary>
        /// <returns></returns>
        private static string Preparada()
        {
            return (new TipoMaterialManager()).Get(_entity.IdTipoMaterial).isGeneroMasculino ? "preparado" : "preparada";
        }

        /// <summary>
        /// Get FechaEscritura DATA
        /// </summary>
        /// <returns></returns>
        private static string FechaEscrituraCompleta()
        {
            return _entity.FechaEscritura == null ? string.Empty : _entity.FechaEscritura.Value.ToShortDateString();
        }

        /// <summary>
        /// Retorno el nombre del mes
        /// </summary>
        /// <param name="month"></param>
        /// <param name="idIdioma"></param>
        /// <returns></returns>
        private static string GetMonthName(object month, int idIdioma)
        {
            if (month == null)
                return string.Empty;

            switch ((int)month)
            {
                case 1:
                    switch (idIdioma)
                    {
                        case 1:
                            return "enero";
                        case 2:
                            return "January";
                        case 3:
                            return "janeiro";
                    }
                    break;
                case 2:
                    switch (idIdioma)
                    {
                        case 1:
                            return "febrero";
                        case 2:
                            return "February";
                        case 3:
                            return "fevereiro";
                    }
                    break;
                case 3:
                    switch (idIdioma)
                    {
                        case 1:
                            return "marzo";
                        case 2:
                            return "March";
                        case 3:
                            return "março";
                    }
                    break;
                case 4:
                    switch (idIdioma)
                    {
                        case 1:
                            return "abril";
                        case 2:
                            return "April";
                        case 3:
                            return "abril";
                    }
                    break;
                case 5:
                    switch (idIdioma)
                    {
                        case 1:
                            return "mayo";
                        case 2:
                            return "May";
                        case 3:
                            return "maio";
                    }
                    break;
                case 6:
                    switch (idIdioma)
                    {
                        case 1:
                            return "junio";
                        case 2:
                            return "June";
                        case 3:
                            return "junho";
                    }
                    break;
                case 7:
                    switch (idIdioma)
                    {
                        case 1:
                            return "julio";
                        case 2:
                            return "July";
                        case 3:
                            return "julho";
                    }
                    break;
                case 8:
                    switch (idIdioma)
                    {
                        case 1:
                            return "agosto";
                        case 2:
                            return "August";
                        case 3:
                            return "agosto";
                    }
                    break;
                case 9:
                    switch (idIdioma)
                    {
                        case 1:
                            return "septiembre";
                        case 2:
                            return "September";
                        case 3:
                            return "setembro";
                    }
                    break;
                case 10:
                    switch (idIdioma)
                    {
                        case 1:
                            return "octubre";
                        case 2:
                            return "October";
                        case 3:
                            return "outubro";
                    }
                    break;
                case 11:
                    switch (idIdioma)
                    {
                        case 1:
                            return "noviembre";
                        case 2:
                            return "November";
                        case 3:
                            return "novembro";
                    }
                    break;
                case 12:
                    switch (idIdioma)
                    {
                        case 1:
                            return "diciembre";
                        case 2:
                            return "December";
                        case 3:
                            return "dezembro";
                    }
                    break;
            }

            return string.Empty;

        }

        /// <summary>
        /// Retorno el articulo según la cantidad de autores
        /// </summary>
        /// <returns></returns>
        private static string Ellos(int idIdioma)
        {
            string retVal;
            var result = from a in _entity.Autorias
                         where a.IdMencion.ToString().Equals(IdAutor)
                         select a;

            switch (idIdioma)
            {
                case 1:
                    retVal = result.Count() > 1 ? " los " : " el";
                    break;
                case 2:
                    retVal = "the";
                    break;
                case 3:
                    retVal = result.Count() > 1 ? " os " : " o";
                    break;
                default:
                    retVal = string.Empty;
                    break;
            }

            return retVal;
        }

        /// <summary>
        /// Retorna la meción del autor según el idioma.
        /// </summary>
        /// <param name="idIdioma"></param>
        /// <returns></returns>
        private static string Es(int idIdioma)
        {
            string retVal;
            var result = from a in _entity.Autorias
                         where a.IdMencion.ToString().Equals(IdAutor)
                         select a;

            switch (idIdioma)
            {
                case 1:
                    retVal = result.Count() > 1 ? "es" : string.Empty;
                    break;
                case 2:
                    retVal = result.Count() > 1 ? "is" : string.Empty;
                    break;
                case 3:
                    retVal = result.Count() > 1 ? "é" : string.Empty;
                    break;
                default:
                    retVal = string.Empty;
                    break;
            }

            return retVal;
        }

        /// <summary>
        /// Get Fuente Data
        /// </summary>
        /// <returns></returns>
        private static string Fuente(int idIdioma)
        {
            if (_entity.IdFuenteContexto.ToString().Equals(IdFuenteReal))
            {
                var tm = (new TipoMaterialManager()).Get(_entity.IdTipoMaterial);

                switch (idIdioma)
                {
                    case 1:
                        return string.Format(" La información que contiene {0} {1} es la relevante para su uso en el aula y por lo tanto no refleja de modo completo la realidad descripta.", GetGenero(idIdioma, !tm.isGeneroMasculino), tm.Descripcion);
                    case 2:
                        return string.Format(" The information included in this {0} is only relevant for the use in class, and it does not reflect the real situation described in a complete manner.", tm.DescripcionIngles);
                    case 3:
                        return string.Format(" A informação que contém {0} {1} é a relevante para seu uso na aula e, pelo tanto, não reflexa de modo completo a realidade descrita.", GetGenero(idIdioma, !tm.isGeneroMasculino), tm.DescripcionPortugues);
                    default:
                        return string.Empty;
                }
            }

            if (_entity.IdFuenteContexto.ToString().Equals(IdFuentePublica))
                switch (idIdioma)
                {
                    case 1:
                        return ", con información pública";
                    case 2:
                        return ", from published sources";
                    case 3:
                        return ", com informação publica";
                }

            return string.Empty;
        }

        /// <summary>
        /// Get FechaImpresion Data
        /// </summary>
        /// <returns></returns>
        private static string FechaImpresionAnioMes(int idIdioma)
        {
            if (_entity.FechaImpresionACES == null)
                return string.Empty;

            var monthName = GetMonthName(_entity.FechaImpresionACES.Value.Month, idIdioma);
            var year = _entity.FechaImpresionACES.Value.Year;

            switch (idIdioma)
            {
                case 1:
                    return string.Format("{0} de {1}", monthName, year);
                case 2:
                    return string.Format("{0}, {1}", monthName, year);
                case 3:
                    return string.Format("{0} de {1}", monthName, year);
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Get Autores Data
        /// </summary>
        /// <returns></returns>
        private static string Autores(object idfilterMencion, string textNoEmpty, int idIdioma)
        {
            switch (idIdioma)
            {
                case 1:
                    return AutoresEspañol(idfilterMencion, textNoEmpty, idIdioma);
                case 2:
                    return AutoresIngles(idfilterMencion, textNoEmpty, idIdioma);
                case 3:
                    return AutoresPortugues(idfilterMencion, textNoEmpty, idIdioma);
                default:
                    return string.Empty;
            }
        }

        private static string AutoresEspañol(object idfilterMencion, string textNoEmpty, int idIdioma)
        {
            var result = string.Empty;
            var isPrimero = true;
            var colaboracion = GetColaboration(idIdioma);
            var asistencia = ThankTheAssistance(idIdioma);
            var autores = new List<string>();

            foreach (var a in _entity.Autorias)
            {
                if (!a.IdMencion.ToString().Equals(idfilterMencion.ToString())) continue;
                var articulo = string.Empty;
                var descripcion = GetDescripcion(a, idIdioma);

                if (!string.IsNullOrEmpty(descripcion))
                {
                    articulo = GetArticuloPersona(a.IdPersona, idIdioma, descripcion);
                    if (textNoEmpty.Equals(colaboracion) || textNoEmpty.Equals(asistencia))
                        articulo = articulo.Replace("el", "del").Replace("la", "de la");
                }

                var autor = string.IsNullOrEmpty(a.SegundoNombre)
                    ? string.Format("{0} {1} {2} {3}", articulo, descripcion, a.Nombre, a.Apellido)
                    : string.Format("{0} {1} {2} {3} {4}", articulo, descripcion, a.Nombre, a.SegundoNombre, a.Apellido);

                autores.Add(autor);
            }

            if (autores.Any())
                result += textNoEmpty;

            for (var i = 0; i < autores.Count(); i++)
            {
                if ((i + 1) == autores.Count())
                    result = string.Format("{0} {2} {1}  ", (result.Length > 3) ? result.Substring(0, (result.Length - 2)) : result, autores.ElementAt(i), GetConector(isPrimero, idIdioma));
                else
                    result += string.Format("{0}, ", autores.ElementAt(i));

                isPrimero = false;
            }

            result = result
                    .Replace("   ", " ") //en algunos lugares deja un espacio de mas
                    .Replace("  ", " ")  //en algunos lugares deja un espacio de mas
                    .Replace("de del", "del")
                    .Replace("de de", "de")
                    .Replace("a del", "del")
                    .Replace("a de la", "de la")
                    .Replace("a el", "del")
                    .Replace("de la Personal IAE.", "del Personal IAE");

            if (_isPublica)
            {
                if (textNoEmpty.Equals(asistencia))
                    result = result.Replace(" y se", ". Se");
            }
            else if (_isReal == false)
            {
                if (textNoEmpty.Equals(colaboracion))
                {
                    result = result.TrimEnd();
                    result = result + " ";
                }
            }

            return (result.Length > 3) ? result.Substring(0, (result.Length - 1)) : result;
        }

        private static string AutoresPortugues(object idfilterMencion, string textNoEmpty, int idIdioma)
        {
            var result = string.Empty;
            var isPrimero = true;
            var colaboracion = GetColaboration(idIdioma);
            var asistencia = ThankTheAssistance(idIdioma);
            var autores = new List<string>();

            foreach (var a in _entity.Autorias)
            {
                if (!a.IdMencion.ToString().Equals(idfilterMencion.ToString())) continue;

                var articulo = string.Empty;
                var descripcion = GetDescripcion(a, idIdioma);

                if (!string.IsNullOrEmpty(descripcion))
                {
                    articulo = GetArticuloPersona(a.IdPersona, idIdioma, descripcion);
                    if (textNoEmpty.Equals(colaboracion) || textNoEmpty.Equals(asistencia))
                        articulo = articulo.Replace("o", "do").Replace("a", "da");
                }

                var autor = string.IsNullOrEmpty(a.SegundoNombre)
                    ? string.Format("{0} {1} {2} {3}", articulo, descripcion, a.Nombre, a.Apellido)
                    : string.Format("{0} {1} {2} {3} {4}", articulo, descripcion, a.Nombre, a.SegundoNombre, a.Apellido);

                autores.Add(autor);
            }

            if (autores.Any())
                result += textNoEmpty;

            for (var i = 0; i < autores.Count(); i++)
            {
                if ((i + 1) == autores.Count())
                    result = string.Format("{0} {2} {1}  ", (result.Length > 3) ? result.Substring(0, (result.Length - 2)) : result, autores.ElementAt(i), GetConector(isPrimero, idIdioma));
                else
                    result += string.Format("{0}, ", autores.ElementAt(i));

                isPrimero = false;
            }

            result = result
                    .Replace("   ", " ")//en algunos lugares deja un espacio de mas
                    .Replace("  ", " ") //en algunos lugares deja un espacio de mas
                    .Replace("a do", "do")
                    .Replace("a da", "da")
                    .Replace("a o", "do");

            if (_isPublica)
            {
                if (textNoEmpty.Equals(asistencia))
                    result = result.Replace(" e se", ". Se");
            }
            else if (!_isReal)
            {
                if (textNoEmpty.Equals(colaboracion))
                {
                    result = result.TrimEnd();
                    result = result + " ";
                }
            }

            return (result.Length > 3) ? result.Substring(0, (result.Length - 1)) : result;
        }

        private static string AutoresIngles(object idfilterMencion, string textNoEmpty, int idIdioma)
        {
            var result = string.Empty;
            var isPrimero = true;
            var colaboracion = GetColaboration(idIdioma);
            var asistencia = ThankTheAssistance(idIdioma);
            var autores = new List<string>();

            foreach (var a in _entity.Autorias.Where(x => x.IdMencion.ToString().Equals(idfilterMencion.ToString())))
            {
                var articulo = string.Empty;
                var descripcion = GetDescripcion(a, idIdioma);

                if (!string.IsNullOrEmpty(descripcion))
                {
                    articulo = GetArticuloPersona(a.IdPersona, idIdioma, descripcion);
                    if (textNoEmpty.Equals(colaboracion) || textNoEmpty.Equals(asistencia))
                        articulo = articulo.Replace("the", "of the");
                }

                var autor = string.IsNullOrEmpty(a.SegundoNombre)
                    ? string.Format("{0} {1} {2} {3}", articulo, descripcion, a.Nombre, a.Apellido)
                    : string.Format("{0} {1} {2} {3} {4}", articulo, descripcion, a.Nombre, a.SegundoNombre, a.Apellido);

                autores.Add(autor);
            }

            if (autores.Any())
                result += textNoEmpty;

            for (var i = 0; i < autores.Count(); i++)
            {
                if ((i + 1) == autores.Count())
                    result = string.Format("{0} {2} {1}  ", (result.Length > 3) ? result.Substring(0, (result.Length - 2)) : result, autores.ElementAt(i), GetConector(isPrimero, idIdioma));
                else
                    result += string.Format("{0}, ", autores.ElementAt(i));

                isPrimero = false;
            }

            result = result
                    .Replace("   ", " ")//en algunos lugares deja un espacio de mas
                    .Replace("  ", " ")//en algunos lugares deja un espacio de mas
                    .Replace("to the", "the")
                    .Replace("of of", "of")
                    .Replace("to of the", "of the")
                    .Replace("the Prof", "Prof");

            if (_isPublica)
            {
                if (textNoEmpty.Equals(asistencia))
                    result = result.Replace(" and we", ". We");
            }
            else if (!_isReal)
            {
                if (textNoEmpty.Equals(colaboracion))
                {
                    result = result.TrimEnd();
                    result = result + " ";
                }
            }

            return (result.Length > 3) ? result.Substring(0, (result.Length - 1)) : result;
        }

        /// <summary>
        /// Retorna el artículo correspondiente al tipo de persona
        /// </summary>
        /// <param name="idPersona"></param>
        /// <param name="idIdioma"></param>
        /// <param name="descripcion"></param>
        /// <returns></returns>
        private static string GetArticuloPersona(object idPersona, int idIdioma, string descripcion)
        {
            var p = (new PersonaManager()).Get((int)idPersona);
            var isFemenino = WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_FEMENINO).Equals(p.Sexo.ToString());

            descripcion = descripcion.Replace(".", string.Empty).Replace(" ", "").Trim().ToLower();

            if (descripcion.Equals("personaliae"))
                isFemenino = false;

            return GetGenero(idIdioma, isFemenino);
        }

        private static string GetGenero(int idIdioma, bool esFemenino)
        {
            string retVal;

            switch (idIdioma)
            {
                case 1:
                    retVal = esFemenino ? "la" : "el";
                    break;
                case 2:
                    retVal = "the";
                    break;
                case 3:
                    retVal = esFemenino ? "a" : "o";
                    break;
                default:
                    retVal = string.Empty;
                    break;
            }

            return retVal;
        }



        private static string ThankTheAssistance(int idIdioma)
        {
            var retVal = string.Empty;
            switch (idIdioma)
            {
                case 1:
                    retVal = " y se agradece la ayuda a  ";
                    break;
                case 2:
                    retVal = " and we thank the assistance of  ";
                    break;
                case 3:
                    retVal = " e se agradece a ajuda a  ";
                    break;
            }

            return retVal;
        }

        private static string GetColaboration(int idIdioma)
        {
            var retVal = string.Empty;
            switch (idIdioma)
            {
                case 1:
                    retVal = " con la colaboración de  ";
                    break;
                case 2:
                    retVal = " with the collaboration of  ";
                    break;
                case 3:
                    retVal = " em colaboração com  ";
                    break;
            }

            return retVal;
        }

        private static string GetDescripcion(Autoria autoria, int idIdioma)
        {
            var retVal = string.Empty;

            if (autoria.Id_Dear == null)
            {
                switch (idIdioma)
                {
                    case 1:
                        retVal = autoria.DescripcionEspanol;
                        break;
                    case 2:
                        retVal = autoria.DescripcionIngles;
                        break;
                    case 3:
                        retVal = autoria.DescripcionPortugues;
                        break;
                }
            }
            else
            {
                var dear = (new DearManager()).Get(autoria.Id_Dear.Value);

                switch (idIdioma)
                {
                    case 1:
                        retVal = dear.DescripcionEspanol;
                        break;
                    case 2:
                        retVal = dear.DescripcionIngles;
                        break;
                    case 3:
                        retVal = dear.DescripcionPortugues;
                        break;
                }
            }

            return retVal;
        }

        private static string GetConector(bool isPrimero, int idIdioma)
        {
            string retVal;

            if (isPrimero)
                retVal = string.Empty;
            else
            {
                switch (idIdioma)
                {
                    case 1:
                        retVal = "y";
                        break;
                    case 2:
                        retVal = "and";
                        break;
                    case 3:
                        retVal = "e";
                        break;
                    default:
                        retVal = string.Empty;
                        break;
                }
            }

            return retVal;
        }

        private static bool EsIsbnPublishing(string isbnMaterial)
        {
            try
            {
                if (string.IsNullOrEmpty(isbnMaterial)) return false;

                var isbnParcial = isbnMaterial.Substring(0, 12);
                var isbnPublishing = WebConfigEntity.GetValueByKay(KEYs.PUBLISHING_ISBN);

                return (isbnParcial.Equals(isbnPublishing));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                ex.Source = "Lumini";
                ex.Data.Add("UserMessage", "El ISBN tiene longitud incorrecta");
                throw ex;
            }
            catch (Exception ex)
            {
                ex.Source = "Lumini";
                ex.Data.Add("UserMessage", "Error con el ISBN");
                throw ex;
            }
        }

        private static string GetEditorial(bool esIaePublishing)
        {
            var editorial = (esIaePublishing
                ? WebConfigEntity.GetValueByKay(KEYs.PUBLISHING_EDITORIAL)
                : WebConfigEntity.GetValueByKay(KEYs.IAE_EDITORIAL));

            return editorial;
        }

        private static string GetImpresoEn(bool esIaePublishing)
        {
            var impresoEn = (esIaePublishing
                ? WebConfigEntity.GetValueByKay(KEYs.PUBLISHING_IMPRESOEN)
                : WebConfigEntity.GetValueByKay(KEYs.IAE_IMPRESOEN));

            return impresoEn;
        }

        private static string GetAutorizacion(bool esIaePublishing)
        {
            var autorizacion = (esIaePublishing
                ? WebConfigEntity.GetValueByKay(KEYs.PUBLISHING_AUTORIZACION)
                : WebConfigEntity.GetValueByKay(KEYs.IAE_AUTORIZACION));

            return autorizacion;
        }

        #endregion
    }
}