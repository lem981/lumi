
using System;
using System.Collections.Generic;
using System.Text;
using System.Reflection;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Comparador por default para la entidad de negocio PedidoIAEPublishingHistoricoEstado
  /// Implementa IComparer para poder utilizar metodos Sort
  /// </summary>
	public class PedidoIAEPublishingHistoricoEstadoComparer : IComparer<PedidoIAEPublishingHistoricoEstado>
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
	        public int Compare(PedidoIAEPublishingHistoricoEstado valueX, PedidoIAEPublishingHistoricoEstado valueY)
        	{
	             //Creates an instance of the specified type using the constructor that best matches the specified parameters.
        	    Object obj = Activator.CreateInstance(typeof(PedidoIAEPublishingHistoricoEstado));
	            // Gets the Display Property Information
	            PropertyInfo sortProperty = typeof(PedidoIAEPublishingHistoricoEstado).GetProperty(fieldSort);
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