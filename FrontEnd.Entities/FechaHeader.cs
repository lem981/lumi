using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FrontEnd.Entities
{
    public class FechaHeader
    {
        public FechaHeader() { }
        public FechaHeader(DateTime fechainicio)
        {
            var f = BuildFechas(fechainicio);
            Lunes = f.Lunes;
            Martes = f.Martes;
            Miercoles = f.Miercoles;
            Jueves = f.Jueves;
            Viernes = f.Viernes;
            Sabado = f.Sabado;

        }

        public DateTime Lunes { get; set; }
        public DateTime Martes { get; set; }
        public DateTime Miercoles { get; set; }
        public DateTime Jueves { get; set; }
        public DateTime Viernes { get; set; }
        public DateTime Sabado { get; set; }
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }

        public FechaHeader BuildFechas(DateTime fechainicio)
        {
            FechaHeader fecha = new FechaHeader();

            switch (fechainicio.DayOfWeek)
            {
                case DayOfWeek.Monday:
                    fecha.Lunes = fechainicio;
                    fecha.Martes = fechainicio.AddDays(1);
                    fecha.Miercoles = fechainicio.AddDays(2);
                    fecha.Jueves = fechainicio.AddDays(3);
                    fecha.Viernes = fechainicio.AddDays(4);
                    fecha.Sabado = fechainicio.AddDays(5);
                    break;
                case DayOfWeek.Tuesday:
                    fecha.Lunes = fechainicio.AddDays(-1);
                    fecha.Martes = fechainicio;
                    fecha.Miercoles = fechainicio.AddDays(1);
                    fecha.Jueves = fechainicio.AddDays(2);
                    fecha.Viernes = fechainicio.AddDays(3);
                    fecha.Sabado = fechainicio.AddDays(4);
                    break;
                case DayOfWeek.Wednesday:
                    fecha.Lunes = fechainicio.AddDays(-2);
                    fecha.Martes = fechainicio.AddDays(-1);
                    fecha.Miercoles = fechainicio;
                    fecha.Jueves = fechainicio.AddDays(1);
                    fecha.Viernes = fechainicio.AddDays(2);
                    fecha.Sabado = fechainicio.AddDays(3);
                    break;
                case DayOfWeek.Thursday:
                    fecha.Lunes = fechainicio.AddDays(-3);
                    fecha.Martes = fechainicio.AddDays(-2);
                    fecha.Miercoles = fechainicio.AddDays(-1);
                    fecha.Jueves = fechainicio;
                    fecha.Viernes = fechainicio.AddDays(1);
                    fecha.Sabado = fechainicio.AddDays(2);
                    break;
                case DayOfWeek.Friday:
                    fecha.Lunes = fechainicio.AddDays(-4);
                    fecha.Martes = fechainicio.AddDays(-3);
                    fecha.Miercoles = fechainicio.AddDays(-2);
                    fecha.Jueves = fechainicio.AddDays(-1);
                    fecha.Viernes = fechainicio;
                    fecha.Sabado = fechainicio.AddDays(1);
                    break;
                case DayOfWeek.Saturday:
                    fecha.Lunes = fechainicio.AddDays(-5);
                    fecha.Martes = fechainicio.AddDays(-4);
                    fecha.Miercoles = fechainicio.AddDays(-3);
                    fecha.Jueves = fechainicio.AddDays(-2);
                    fecha.Viernes = fechainicio.AddDays(-1);
                    fecha.Sabado = fechainicio;
                    break;

            }

            return fecha;
        }
    }
}
