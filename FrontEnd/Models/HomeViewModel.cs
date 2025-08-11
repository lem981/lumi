using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using FrontEnd.BusinessLogic.MaterialDigital_WS;
using FrontEnd.Entities;
using System.Web.Script.Serialization;
using FrontEnd.BusinessLogic;

namespace FrontEnd.Models
{
    public class HomeViewModel:FiltrosViewModel
    {
        private MaterialDigitalSoapClient _service = new MaterialDigitalSoapClient();
        private CryptographyManager _cryptographyManager = new CryptographyManager();
        private string _culture = System.Threading.Thread.CurrentThread.CurrentUICulture.Name;
        private TimeSpan LIMITE_MAÑANA = new TimeSpan(12,0,0);
        private TimeSpan LIMITE_TARDE = new TimeSpan(18, 0, 0);
        
        public string LinkEnvio { get; set; }
        public string LinkMaterialExtracurricular { get; set; }
        public string LinkOneDrive { get; set; }
        public FechaHeader Fechas { get; set; }
        public List<BloquePorTurno> Bloques{get;set;}
        public List<BloqueFrontEnd> BloquesListado { get; set; }
        public string PesoEnvio { get; set; }
        public DateTime FechaListado { get; set; }

        public HomeViewModel() 
        {
            Fechas = new FechaHeader(); 
            Bloques = new List<BloquePorTurno>();
            BloquesListado = new List<BloqueFrontEnd>();
        }


        public HomeViewModel(int programaId, int moduloId, int materiaId) {
            Bloques = new List<BloquePorTurno>();
            Fechas = new FechaHeader();
            
            var bloques= _service.GetList(programaId,moduloId,materiaId,_culture);
            PesoEnvio = this.CalcularPesoEnvio(bloques);
            BloqueListaFrontEnd b = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);
            var usuario = HttpContext.Current.User.Identity.Name;

            _cryptographyManager.GenerarLinks(b,programaId,moduloId, usuario);
            FechaListado = DateTime.MinValue;
            LinkEnvio = b.Link;
            LinkMaterialExtracurricular = b.LinkMaterialExtracurricular;
            LinkOneDrive = b.LinkOneDrive;
            BloquesListado = b.Bloques;
            ModuloId = moduloId.ToString();
            
        }

        public HomeViewModel( int idPrograma, int idModulo,int idMateria,int idBloque) {
            Bloques = new List<BloquePorTurno>();
            Fechas = new FechaHeader();

            PesoEnvio = this.CalcularPesoEnvio(_service.GetList(idPrograma, idModulo, idMateria, _culture));
            var bloque = _service.GetListByIdBloque(idPrograma, idModulo, idMateria, idBloque, _culture);
            BloqueListaFrontEnd b = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloque);
            var usuario = System.Web.HttpContext.Current.User.Identity.Name;

            _cryptographyManager.GenerarLinks(b,idPrograma,idModulo, usuario);
            LinkEnvio = b.Link;
            FechaListado = b.Bloques.First().Fecha;
            LinkMaterialExtracurricular = b.LinkMaterialExtracurricular;
            LinkOneDrive = b.LinkOneDrive;
            BloquesListado = b.Bloques;
            ModuloId = idModulo.ToString();
            
        }

        public HomeViewModel(int idPrograma, int idModulo, int idMateria, DateTime fecha) {
            Bloques = new List<BloquePorTurno>();
            Fechas = new FechaHeader();

            PesoEnvio = this.CalcularPesoEnvio(_service.GetList(idPrograma, idModulo, idMateria, _culture));
            var bloques = _service.GetListByFecha(idPrograma, idModulo, idMateria, fecha, _culture);
            BloqueListaFrontEnd b = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);
            var usuario = HttpContext.Current.User.Identity.Name;

            _cryptographyManager.GenerarLinks(b,idPrograma,idModulo, usuario);
            FechaListado = fecha;
            LinkEnvio = b.Link;
            LinkMaterialExtracurricular = b.LinkMaterialExtracurricular;
            LinkOneDrive = b.LinkOneDrive;
            BloquesListado = b.Bloques;
            ModuloId = idModulo.ToString();
        }

        public HomeViewModel(DateTime fechaInicio,int programaId, int moduloId,int materiaId) {

            BloquesListado = new List<BloqueFrontEnd>();
            
            var bloquesServicio = _service.GetCronograma(programaId,moduloId,materiaId,fechaInicio,true);
            BloqueListaFrontEnd b = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloquesServicio);
            PesoEnvio = this.CalcularPesoEnvio(_service.GetList(programaId, moduloId, materiaId, _culture));
            var usuario = HttpContext.Current.User.Identity.Name;

            _cryptographyManager.GenerarLinks(b,programaId,moduloId, usuario);
            LinkEnvio = b.Link;
            LinkMaterialExtracurricular = b.LinkMaterialExtracurricular;
            LinkOneDrive = b.LinkOneDrive;
            Bloques = this.BuildBloquesPorTurno(b.Bloques);
            
            var firstBloque = Bloques.First().Bloques.OrderBy(bl=>bl.Fecha).First();
            
            Fechas= new FechaHeader(firstBloque.Fecha);
            Fechas.FechaInicial = b.FechaInicial;
            Fechas.FechaFinal = b.FechaFinal;
            ModuloId = moduloId.ToString();
        }

        public List<BloquePorTurno> BuildBloquesPorTurno(List<BloqueFrontEnd> bloques){
            var bloquesMañana = new BloquePorTurno();     
            var bloquesTarde = new BloquePorTurno();
            var bloquesNoche = new BloquePorTurno();

            if (_culture.StartsWith("es"))
            {
                bloquesMañana.Horario = "Mañana";
                bloquesTarde.Horario = "Tarde";
                bloquesNoche.Horario="Noche";
            }
            else
            {
                bloquesMañana.Horario = "Morning";
                bloquesTarde.Horario = "Afternoon";
                bloquesNoche.Horario = "Evening";
            }
            List<BloquePorTurno> bloquesPorTurnoList = new List<BloquePorTurno>();
            foreach (var bloqueHorario in bloques.OrderBy(bli => bli.Turno)){
                
                string[] horaInicioSplit = bloqueHorario.Horario.Split('-');
                var horaInicio = Convert.ToDateTime(horaInicioSplit[0]);
                var hora = new TimeSpan(horaInicio.Hour, horaInicio.Minute, horaInicio.Second);

                if (hora < LIMITE_MAÑANA) {
                    bloquesMañana.Bloques.Add(bloqueHorario);
                }
                else if (hora < LIMITE_TARDE)
                {
                    bloquesTarde.Bloques.Add(bloqueHorario);
                }
                else {
                    bloquesNoche.Bloques.Add(bloqueHorario);
                }
            }

            if (bloquesMañana.Bloques.Count > 0)
            {
                bloquesPorTurnoList.Add(bloquesMañana);
            }
            if (bloquesTarde.Bloques.Count > 0)
            {
                bloquesPorTurnoList.Add(bloquesTarde);
            }
            if (bloquesNoche.Bloques.Count > 0)
            {
                bloquesPorTurnoList.Add(bloquesNoche);
            }

            return bloquesPorTurnoList;

        }
        public HomeViewModel(DateTime fechaInicio,string command,int programaId,int moduloId,int materiaId,DateTime fechaPrograma) {
            BloquesListado = new List<BloqueFrontEnd>();
            
            Fechas = new FechaHeader(fechaInicio);
            bool avanzar = false;
            
            switch (command) { 
                case "Next":
                    Fechas.Lunes = Fechas.Lunes.AddDays(7);
                    Fechas.Martes = Fechas.Martes.AddDays(7);
                    Fechas.Miercoles = Fechas.Miercoles.AddDays(7);
                    Fechas.Jueves = Fechas.Jueves.AddDays(7);
                    Fechas.Viernes = Fechas.Viernes.AddDays(7);
                    Fechas.Sabado = Fechas.Sabado.AddDays(7);
                    avanzar = true;
                    break;
                case "Prev":
                    Fechas.Lunes = Fechas.Lunes.AddDays(-7);
                    Fechas.Martes = Fechas.Martes.AddDays(-7);
                    Fechas.Miercoles = Fechas.Miercoles.AddDays(-7);
                    Fechas.Jueves = Fechas.Jueves.AddDays(-7);
                    Fechas.Viernes = Fechas.Viernes.AddDays(-7);
                    Fechas.Sabado = Fechas.Sabado.AddDays(-7);

                    if (Fechas.Lunes < fechaPrograma)
                    {
                        avanzar = true;
                    }
                    else {
                        avanzar = false;
                    }
                    break;
            }
            var usuario = HttpContext.Current.User.Identity.Name;
            var bloques = _service.GetCronograma(programaId, moduloId, materiaId, Fechas.Lunes,avanzar);
            BloqueListaFrontEnd b = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);
            PesoEnvio = this.CalcularPesoEnvio(_service.GetList(programaId, moduloId, materiaId, _culture));
            _cryptographyManager.GenerarLinks(b,programaId,moduloId, usuario);
            LinkEnvio = b.Link;
            LinkMaterialExtracurricular = b.LinkMaterialExtracurricular;
            LinkOneDrive = b.LinkOneDrive;
            Bloques = this.BuildBloquesPorTurno(b.Bloques);
            var firstBloque = Bloques.First().Bloques.First();
            Fechas = new FechaHeader(firstBloque.Fecha);
            Fechas.FechaInicial = b.FechaInicial;
            Fechas.FechaFinal = b.FechaFinal;
            ModuloId = moduloId.ToString();
        }

        protected string CalcularPesoEnvio(string serviceResponse) {
            int pesoInt = 0;
            BloqueListaFrontEnd b = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(serviceResponse);
            
            foreach (var bl in b.Bloques)
            {
                pesoInt += bl.PesoTotal;
            }
            return string.Format("{0:0.00}", Math.Truncate((((Convert.ToDouble(pesoInt) / 1024) / 1024) * 100)) / 100);
        }
    }
}
