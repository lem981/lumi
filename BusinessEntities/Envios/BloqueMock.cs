using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    public class BloqueMock
    {

        public IList<Bloque> getBloques( int  IdLineaPrograma ,int  IdPrograma,  int  IdEdicion , int  IdModulo ,int?  IdMateria )
        {
            IList<Bloque> bloques = new List<Bloque>();

            for (int h = 0; h < 5; h++)
            {
                Bloque bloque = new Bloque();
                //bloque.IdBloque = h;
                bloque.Materia = "matematica";
                bloque.Titulo = "bloque de integrales";
                bloque.Turno = 55;
                bloque.Terminado = IdModulo == 1;

                Actividad actividad = new Actividad();

                for (int i = 0; i < 10; i++)
                {
                    Material material = new Material();
                    material.NombreAdjunto = "nombreAdjunto";
                    material.ReferenciaAlDocumento = "referencia al documento" + i + h;
                    
                    actividad.Materiales.Add(material);
                }

                bloque.Actividades.Add(actividad);
                bloques.Add(bloque); 
            }

            return bloques;
        }





    }
}
