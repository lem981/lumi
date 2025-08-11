using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class ManagerEnviosMock
    {

        
        



        public Envio getEnvio()
        {
            Envio e = new Envio();

            //e.IdEnvio = 1;
            e.FechaCreacion = DateTime.Now;
            e.Materia = "Matematica";
            e.Modulo = "Primer Modulo";
            e.Edicion = "tercera edicion";
            e.Programa = "programa ejecutivo";

            e.estado.Nombre = "Alta";
            e.FechaEstado = DateTime.Now.AddMonths(1);



            Bloque bloque = new Bloque();
            //bloque.IdBloque = 2;
            bloque.Materia = "matematica";
            bloque.Titulo = "bloque de integrales";
            bloque.Turno = 55;
            bloque.Fecha = DateTime.Now.AddDays(2);

            Actividad actividad = new Actividad();

            for (int i = 0; i < 10; i++)
            {
                Material material = new Material();
                //material.IdMaterial = i + 3;
                material.NombreAdjunto = "nombreAdjunto";
                material.ReferenciaAlDocumento = "referencia al documento" + i;
                material.Origen = "IAE";
                actividad.Materiales.Add(material);
            }

            for (int j = 0; j < 10; j++)
            {
                Destinatario d = new Destinatario();
                new ReflectionManager().setId(d, "TipoDocumento", "DNI");
                new ReflectionManager().setId(d, "Documento", "3390653" + j);

                d.EMail = "juan_agustin@gmail.com" + j;
                d.Apellido = "Perez" + j;
                d.Nombre = "Juan Agustin" + j;
                d.SegundoNombre = "Agustin" + j;
                d.Activo = false;

                //d.Aperturas = j + 5;
                //d.Impresiones = j + 8;
                //d.ImpresionesSinLimite = false;
                //d.AperturasSinLimite = j > 5 ? true : false;
                //d.CopiaLocal = true;
                //d.FechaCaducidad = DateTime.Now.AddMonths(j + 2);
                //d.MarcaDeAgua = true;

                e.Destinatarios.Add(d);
            }

            bloque.Actividades.Add(actividad);
            e.Bloques.Add(bloque);

            return e;
        }

        public List<Destinatario> GetListDestinatariosAgregados()
        {
            return new List<Destinatario>();
        }
    }
}
