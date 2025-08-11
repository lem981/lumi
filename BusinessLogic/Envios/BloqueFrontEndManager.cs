using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class BloqueFrontEndManager
    {
        private BloqueFrontEndDataAccess _bloqueFrontEndDataAccess = new BloqueFrontEndDataAccess();

        public BloqueListaFrontEnd GetCronograma(int idPrograma, int idModulo, int idMateria, DateTime fechaIni, bool avanzar)
        {
            List<BloqueFrontEnd> bloquesAux; 
            DateTime fechaPrimerBloque = new DateTime();
            DateTime fechaUltimoBloque = new DateTime();
            string materialExtracurricular = String.Empty;
            string linkOneDrive = string.Empty;
            _bloqueFrontEndDataAccess.GetFechasBloques(idPrograma, idModulo, idMateria,ref fechaPrimerBloque, ref fechaUltimoBloque, ref materialExtracurricular, ref linkOneDrive);

            // si la fecha solicitada es mayor que la fecha del bloque solamente traigo la ultima semana
            if (fechaIni >= fechaUltimoBloque)
                bloquesAux = _bloqueFrontEndDataAccess.GetList(idPrograma, idModulo, idMateria, GetLunesActual(fechaUltimoBloque), fechaUltimoBloque);
            else
            {
                if (avanzar)
                {
                    bloquesAux = _bloqueFrontEndDataAccess.GetList(idPrograma, idModulo, idMateria, GetLunesActual(fechaIni), fechaUltimoBloque);
                    DateTime ultimoDiaSemana = GetSabadoSiguiente(bloquesAux[0].Fecha);
                    bloquesAux = bloquesAux.FindAll(b => b.Fecha <= ultimoDiaSemana);
                }
                else
                {
                    bloquesAux = _bloqueFrontEndDataAccess.GetList(idPrograma, idModulo, idMateria, fechaPrimerBloque, GetSabadoSiguiente(fechaIni));
                    DateTime ultimoDiaSemana = GetLunesActual(bloquesAux.Last().Fecha);
                    bloquesAux = bloquesAux.FindAll(b => b.Fecha >= ultimoDiaSemana);
                }
            }

            foreach (BloqueFrontEnd b in bloquesAux)
            {
                b.Profesores = new ProfesorFrontEndManager().GetList(b.IdBloque,b.IdEnvio);
                if (string.IsNullOrEmpty(b.Materia))
                    b.Materia = new BloqueFrontEndDataAccess().GetAreaBloque(b.IdBloque);
            }

            var bloqueLista = new BloqueListaFrontEnd()
            {
                Bloques = bloquesAux,
                FechaInicial = fechaPrimerBloque,
                FechaFinal = fechaUltimoBloque,
                MaterialExtracurricular = materialExtracurricular ?? String.Empty,
                LinkOneDrive = linkOneDrive
            };

            return bloqueLista;
        }

        private static DateTime GetSabadoSiguiente(DateTime fecha)
        {
            int offset =  DayOfWeek.Saturday - fecha.DayOfWeek;

            DateTime sabado = fecha.AddDays(offset);
            return sabado;
        }

        private static DateTime GetLunesActual(DateTime fecha)
        {
            int offset = fecha.DayOfWeek - DayOfWeek.Monday;

            DateTime lunes = fecha.AddDays(-offset);
            return lunes;
        }

        public BloqueListaFrontEnd GetListado(int idPrograma, int idModulo, int idMateria, DateTime fecha, string culture)
        {
            List<BloqueFrontEnd> bloquesAux;
            DateTime fechaPrimerBloque = new DateTime();
            DateTime fechaUltimoBloque = new DateTime();
            string materialExtracurricular = String.Empty;
            string linkOneDrive = string.Empty;
            _bloqueFrontEndDataAccess.GetFechasBloques(idPrograma, idModulo, idMateria, ref fechaPrimerBloque, ref fechaUltimoBloque, ref materialExtracurricular, ref linkOneDrive);

            bloquesAux = _bloqueFrontEndDataAccess.GetList(idPrograma, idModulo, idMateria, fecha, fecha);

            return GenerarListado(bloquesAux, fechaPrimerBloque, fechaUltimoBloque, materialExtracurricular,culture, linkOneDrive);
        }

        public BloqueListaFrontEnd GetListado(int idPrograma, int idModulo, int idMateria, int idBloque,string culture)
        {
            List<BloqueFrontEnd> bloquesAux;
            DateTime fechaPrimerBloque = new DateTime();
            DateTime fechaUltimoBloque = new DateTime();
            string materialExtracurricular = String.Empty;
            string linkOneDrive = string.Empty;
            _bloqueFrontEndDataAccess.GetFechasBloques(idPrograma, idModulo, idMateria, ref fechaPrimerBloque, ref fechaUltimoBloque, ref materialExtracurricular, ref linkOneDrive);

            bloquesAux = _bloqueFrontEndDataAccess.GetList(idPrograma, idModulo, idMateria, idBloque);

            return GenerarListado(bloquesAux, fechaPrimerBloque, fechaUltimoBloque, materialExtracurricular,culture, linkOneDrive);
        }

        public BloqueListaFrontEnd GetListado(int idPrograma, int idModulo, int idMateria,string culture)
        {
            List<BloqueFrontEnd> bloquesAux;
            DateTime fechaPrimerBloque = new DateTime();
            DateTime fechaUltimoBloque = new DateTime();
            string materialExtracurricular = String.Empty;
            string linkOneDrive = string.Empty;
            _bloqueFrontEndDataAccess.GetFechasBloques(idPrograma, idModulo, idMateria, ref fechaPrimerBloque, ref fechaUltimoBloque, ref materialExtracurricular, ref linkOneDrive);

            bloquesAux = _bloqueFrontEndDataAccess.GetList(idPrograma, idModulo, idMateria);

            return GenerarListado(bloquesAux, fechaPrimerBloque, fechaUltimoBloque, materialExtracurricular, culture, linkOneDrive);
        }


        private static BloqueListaFrontEnd GenerarListado(List<BloqueFrontEnd> bloquesAux, DateTime fechaPrimerBloque, DateTime fechaUltimoBloque, string materialExtracurricular,string culture, string linkOneDrive)
        {

            foreach (BloqueFrontEnd b in bloquesAux)
            {
                b.Profesores = new ProfesorFrontEndManager().GetList(b.IdBloque,b.IdEnvio);
                if (String.IsNullOrEmpty(b.Materia))
                    b.Materia = new BloqueFrontEndDataAccess().GetAreaBloque(b.IdBloque);
                b.Actividades = new ActividadFrontEndManager().GetList(b,culture);
                b.ModificacionesBloque = new ModificacionBloqueManager().GetList(b);
            }

            var bloqueLista = new BloqueListaFrontEnd()
            {
                Bloques = bloquesAux,
                FechaInicial = fechaPrimerBloque,
                FechaFinal = fechaUltimoBloque,
                MaterialExtracurricular = materialExtracurricular ?? String.Empty,
                LinkOneDrive = linkOneDrive ?? String.Empty
            };

            return bloqueLista;
        }



    }
}
