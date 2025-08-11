using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	public static class HelperString 
	{

        /// <summary>
        /// Elimina caráteres especiales
        /// </summary>
        /// <param name="Cadena"></param>
        public static string EliminarCaracteresEspeciales(string cadena)
        {

            if (string.IsNullOrEmpty(cadena))
                return cadena;

            var arrayCaracteresInvalidos = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_INVALIDOS_ARCHIVO"].Split('|');
            Array.Resize<string>(ref arrayCaracteresInvalidos, arrayCaracteresInvalidos.Length + 1);
            arrayCaracteresInvalidos[arrayCaracteresInvalidos.Length - 1] = "|";

            var arrayCaracteresReemplazo = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_REEMPLAZO"].Split('|');
            Array.Resize<string>(ref arrayCaracteresReemplazo, arrayCaracteresReemplazo.Length + 1);
            arrayCaracteresReemplazo[arrayCaracteresReemplazo.Length - 1] = "-";

            for (var i = 0; i < arrayCaracteresInvalidos.Length; i++)
            {
                if (cadena.Contains(arrayCaracteresInvalidos[i]))
                {
                    cadena = cadena.Replace(arrayCaracteresInvalidos[i], arrayCaracteresReemplazo[i]);
                }
            }

            return cadena;
        }

        /// <summary>
        /// Elimina caráteres especiales
        /// </summary>
        /// <param name="Cadena"></param>
        public static string EliminarCaracteresEspecialesExceptoApostrofes(string cadena)
        {

            if (string.IsNullOrEmpty(cadena))
                return cadena;

            var arrayCaracteresInvalidos = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_INVALIDOS_ARCHIVO"].Split('|');
            var arrayCaracteresReemplazo = System.Configuration.ConfigurationSettings.AppSettings["CARACTERES_REEMPLAZO_EXCEPTO_APOSTROFE"].Split('|');
            for (var i = 0; i < arrayCaracteresInvalidos.Length; i++)
            {
                if (cadena.Contains(arrayCaracteresInvalidos[i]))
                {
                    cadena = cadena.Replace(arrayCaracteresInvalidos[i], arrayCaracteresReemplazo[i]);
                }
            }

            return cadena;
        }

        public static string Reverse(string s)
        {
            char[] charArray = s.ToCharArray();
            Array.Reverse(charArray);
            return new string(charArray);
        }


        public static string FirstLetterToUpper(string str)
        {
            if (str == null)
                return null;

            if (str.Length > 1)
                return char.ToUpper(str[0]) + str.Substring(1);

            return str.ToUpper();
        }
		
        public static string GetLast(string source, int tail_length)
        {
            if (tail_length >= source.Length)
                return source;
            return source.Substring(source.Length - tail_length);
        }

	}
}