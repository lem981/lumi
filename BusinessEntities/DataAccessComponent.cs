using System;
using System.Reflection;
using System.Collections;

namespace Lumini.BusinessEntities
{
    /// <summary>
    /// Clase padre de todas las clases de acceso a datos
    /// </summary>
	public class DataAccessComponent : BusinessComponent
	{

	        /// <summary>
	        /// Atributo de la entidad que almacena el identificador (id)
	        /// </summary>
	        public  string valueMember = "Id";
	        /// <summary>
	        /// Atributo de la entidad que almacena el texto a mostrar.
	        /// </summary>
	        public string displayMember = "Descripcion";

	        /// <summary>
	        /// Asigna un item generico a la lista pasada por parametro
	        /// </summary>
	        /// <param name="list">Lista a la que se agrega el item</param>
	        /// <param name="type">Tipo del objeto que contiene la lista</param>
	        /// <param name="value">Valor del item que se agrega</param>
	        /// <param name="displayText">Texto del item que se agrega</param>
	        public void AddItem(IList list, Type type, string value, string displayText)
	        {
	            //Creates an instance of the specified type using the constructor that best matches the specified parameters.
	            Object obj = Activator.CreateInstance(type);
	
	            // Gets the Display Property Information
	            PropertyInfo displayProperty = type.GetProperty(displayMember);
	
	            // Sets the required text into the display property
	            displayProperty.SetValue(obj, displayText, null);

	            // Gets the Value Property Information
	            PropertyInfo valueProperty = type.GetProperty(valueMember);

	            // Sets the required value into the value property
	            valueProperty.SetValue(obj, Convert.ChangeType(value, valueProperty.PropertyType), null);

	            // Insert the new object on the list
	            list.Insert(0, obj);
        	}

	}
}