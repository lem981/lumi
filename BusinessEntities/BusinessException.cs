using System;

namespace Lumini.BusinessEntities
{
    /// <summary>
    /// Clase base de todas las excepciones de negocio
    /// </summary>
    public class BusinessException : Exception
    {
        /// <summary>
        /// Constructor de clase base de las excepciones de negocio
        /// </summary>
        /// <param name="message">El mensaje de la exception</param>
        public BusinessException(string message)
            : base(message)
        {
        }
    }
}