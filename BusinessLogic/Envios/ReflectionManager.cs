using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Reflection;

namespace Lumini.BusinessLogic.Envios
{
    public class ReflectionManager
    {
        /// <summary>
        /// setea el valor de un id privado (atravez de reflection) en el objeto y en todos sus objetos descendientes
        /// </summary>
        /// <param name="objeto"> objeto de  al que se quiere guardar un ID privado</param>
        /// <param name="nombrePropiedad"></param>
        /// <param name="valorPropiedad"></param>
        public void setIdInAllElements(object objeto, string nombreId, int valorId)
        {
            foreach (var property in objeto.GetType().GetProperties())
            {
                try
                {
                    if (property.Name.Equals(nombreId))
                        property.SetValue(objeto, valorId, null);

                }
                catch (Exception ee)
                {
                }
                try
                {
                    // si no es un tipo de dato nativo 
                    if (!property.PropertyType.Namespace.Equals("System"))
                    {
                        var hijo = property.GetValue(objeto, null);
                        if (hijo == null)
                        {
                        }

                        if (property.PropertyType.Namespace.Equals("System.Collections.Generic"))
                        {
                            foreach (var elem in (IEnumerable)hijo)
                                setIdInAllElements(elem, nombreId, valorId);
                        }
                        else if (hijo != null)
                            setIdInAllElements(hijo, nombreId, valorId);
                    }
                }
                catch (Exception ee)
                {
                }
        }
        }

        public void setId(object objeto, string nombreId, object valorId)
        {
            objeto.GetType().GetProperty(nombreId).SetValue(objeto, valorId, null);
        }



    }
}
