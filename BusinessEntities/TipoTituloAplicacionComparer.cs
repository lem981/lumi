
using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Comparador por default para la entidad de negocio TipoTituloAplicacion
  /// Implementa IComparer para poder utilizar metodos Sort
  /// </summary>
	public class TipoTituloAplicacionComparer : IComparer<TipoTituloAplicacion>
	{

	        /// <summary>
	        /// Atributo que define la propiedad del objeto por la cual se va a ordenar
	        /// </summary>
	        public string fieldSort = "Descripcion";

		/// <summary>
		/// Metodo para comparar usando Sort()
		/// </summary>
		/// <param name="valueX">1er objeto a Comparar</param>
		/// <param name="valueY">2do objeto a Comparar</param>
	        public int Compare(TipoTituloAplicacion valueX, TipoTituloAplicacion valueY)
        	{
	             //Creates an instance of the specified type using the constructor that best matches the specified parameters.
        	    Object obj = Activator.CreateInstance(typeof(TipoTituloAplicacion));
	            // Gets the Display Property Information
	            PropertyInfo sortProperty = typeof(TipoTituloAplicacion).GetProperty(fieldSort);
        	    // Sets the required text into the display property
	            string x = Convert.ToString(sortProperty.GetValue(valueX, null));
        	    string y = Convert.ToString(sortProperty.GetValue(valueY, null));
            
	            if (x == null)
	            {
	                if (y == null)
	                {
	                    // If x is null and y is null, they're
	                    // equal. 
        	            return 0;
	                }
                	else
        	        {
	                    // If x is null and y is not null, y
        	            // is greater. 
                	    return -1;
	                }
	            }
	            else
        	    {
	                // If x is not null...
        	        //
                	if (y == null)
	                // ...and y is null, x is greater.
        	        {
	                    return 1;
	                }
	                else
	                {
	                   return x.CompareTo(y);
	                }
	            }
	        }

	}
}