using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.IO;
using System.Configuration;
using VLWindowsServiceScheduler;
using System.Timers;
using Lumini.BusinessLogic.Envios;
using Lumini.BusinessEntities.Envios;
using System.Threading;

namespace MaterialDigital.NotificadorGDC
{
    partial class Notificaciones_GDC : ServiceBase
    {
        private System.Timers.Timer _timer = new System.Timers.Timer();
        string _valorUltimoError = string.Empty;
        DateTime _ultimoLog = new DateTime();
        private EnvioManager _envioManager = new EnvioManager();
        private NotificacionDestinatarioGCManager _notificacionesManager = new NotificacionDestinatarioGCManager();
        private ModificacionBloqueManager _modificacionBloqueManager = new ModificacionBloqueManager();
        private MailManager _mailManager = new MailManager();
        private TimeSpan LIMITE_MAÑANA = new TimeSpan(12, 0, 0);
        private TimeSpan LIMITE_TARDE = new TimeSpan(18, 0, 0);

        public Notificaciones_GDC()
        {
            InitializeComponent();
            //RR:Descomentar esta línea y el método sobrecargado para poder debuggear el servicio
            //_timer_Elapsed(new object(), null);
        }

        protected override void OnStart(string[] args)
        {
            _timer = new System.Timers.Timer();
            _timer.Elapsed += new ElapsedEventHandler(_timer_Elapsed);
            if (Convert.ToBoolean(GetConfigValue(ConfiguracionKey.SCHEDULER_ON)))
            {
                WindowsServiceSchedler(_timer);
            }
            else
            {
                _timer.Interval = ((int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL)) * 60) * 1000);
                _timer.Start();

            }



        }

        protected override void OnStop()
        {
            _timer.Stop();

        }

        

        #region MetodoOriginalAntiguo

        //void _timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        //{
        //    try
        //    {
        //        #region Process ProcessFeefoResults
        //        _timer.Stop();

        //        try
        //        {
        //            log("Corrió a las: " + DateTime.Now.ToString());


        //            StringBuilder sb = new StringBuilder();


        //            //traer envios en estado enviado
        //            var envios = _envioManager.GetListEnviado();

        //            //por cada envio, traer las gestiones de cambio de la fecha, actividades nuevas/modificadas, profesores nuevos/modificados.
        //            foreach (var envio in envios)
        //            {
        //                envio.Bloques = new BloqueManager().GetList(envio.IdEnvio);
        //                envio.GestionesDeCambio = new GestionDeCambioManager().GetList(envio.IdEnvio);

        //                var sbProfesores = new StringBuilder();
        //                sbProfesores.Append("<u>Profesores del Programa:</u> </br>");
        //                sbProfesores.Append("<ul>");

        //                //var sbActividades = new StringBuilder();
        //                //sbActividades.Append("<u>Programación de actividades:</u> </br>");
        //                //sbActividades.Append("<ul>");

        //                var sbAulas = new StringBuilder();
        //                sbAulas.Append("<u>Modificaciones de Aulas:</u> </br>");
        //                sbAulas.Append("<ul>");

        //                sb.Append("Estimada/o, </br></br>");
        //                sb.Append("Se realizaron cambios en el  Programa  " + envio.Programa + " – " + envio.Modulo + ". A continuación podrá visualizar un resumen de los cambios que surgieron en el programa durante el día de hoy. También podrá consultarlos de manera online accediendo al portal de <a href='" + ConfigurationSettings.AppSettings["URL_FRONT_END"].ToString() + "'>Material Académico</a> los cuales estarán marcados con la alerta correspondiente. Le recordamos que en caso de existir cambios en el material, deberá descargarlos nuevamente para su posterior lectura.  </br></br>");

        //                bool hayCambios = false;
        //                bool hayCambioAula = false;
        //                bool hayCambiosProfesor = false;
        //                //bool hayCambiosActividades = false;
        //                if (envio.GestionesDeCambio.Any(gc => gc.Fecha.Date.Equals(DateTime.Now.Date) && gc.Fecha > envio.FechaEnviado && gc.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Material)))
        //                {
        //                    List<GestionDeCambio> gestionesdecambio = envio.GestionesDeCambio.Where(gc => gc.Fecha.Date.Equals(DateTime.Now.Date) && gc.Fecha > envio.FechaEnviado && gc.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Material)).ToList();
        //                    hayCambios = true;

        //                    sb.Append("<u>Materiales Académicos:</u></br>");
        //                    sb.Append("<ul>");

        //                    foreach (var gdc in gestionesdecambio)
        //                    {
        //                        Bloque bloque = envio.Bloques.SingleOrDefault(b => b.IdSiplac.Equals(gdc.IdBloqueSiplac));
        //                        var bloqueTitulo = GetBloqueTitulo(bloque);
        //                        List<MaterialCambio> materialesCambio = new MaterialCambioManager().GetList(gdc.IdSiplac);

        //                        //si materialescambio.count ==0 es una modificación.

        //                        if (materialesCambio.Count > 0)
        //                        {
        //                            if (materialesCambio.Any(m => m.Agregado))
        //                            {
        //                                var material = materialesCambio.Single(m => m.Agregado);
        //                                sb.Append("<li> " + bloque.Fecha.ToShortDateString() + " - Se agregó el material " + material.Titulo.Trim() + " en el bloque " + bloqueTitulo + " con horario de " + bloque.Horario + " hs.</li>");

        //                            }
        //                            if (materialesCambio.Any(m => m.Eliminado))
        //                            {
        //                                var material = materialesCambio.Single(m => m.Eliminado);
        //                                sb.Append("<li> " + bloque.Fecha.ToShortDateString() + " - Se eliminó el material " + material.Titulo.Trim() + " en el bloque " + bloqueTitulo + " con horario de " + bloque.Horario + " hs.</li>");
        //                            }
        //                        }
        //                        else
        //                        {
        //                            //material modificado
        //                        }

        //                    }
        //                    sb.Append("</ul></br></br>");

        //                }

        //                foreach (var bloque in envio.Bloques)
        //                {

        //                    var bloqueTitulo = GetBloqueTitulo(bloque);

        //                    var sbProfesoresAtomico = new StringBuilder();
        //                    List<GestionDeCambio> gestionesdecambio = envio.GestionesDeCambio.Where(gc => gc.Fecha.Date.Equals(DateTime.Now.Date) && gc.Fecha > envio.FechaEnviado && gc.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Profesor) && gc.IdBloqueSiplac.Equals(bloque.IdSiplac)).ToList();
        //                    bool hayCambiosProfesorAtomico = false;

        //                    //Profesor Eliminado o GDC de profesor.
        //                    if (gestionesdecambio.Count > 0)
        //                    {
        //                        hayCambios = true;
        //                        hayCambiosProfesor = true;
        //                        hayCambiosProfesorAtomico = true;
        //                        sbProfesoresAtomico.Append("<li> " + bloque.Fecha.ToShortDateString() + " - Se modificaron los profesores en el bloque " + bloqueTitulo + " con horario de " + bloque.Horario + " hs. </li>");

        //                    }

        //                    //Profesor Nuevo, Actualizado
        //                    foreach (var a in bloque.Actividades)
        //                    {

        //                        if (a.Profesores.Any(p => p.EsNuevo && p.FechaAlta.Date.Equals(DateTime.Now.Date)))
        //                        {
        //                            hayCambios = true;
        //                            hayCambiosProfesor = true;
        //                            hayCambiosProfesorAtomico = true;
        //                            List<Profesor> profesores = a.Profesores.Where(p => p.EsNuevo && p.FechaAlta.Date.Equals(DateTime.Now.Date)).ToList();
        //                            foreach (var prof in profesores)
        //                            {
        //                                sbProfesoresAtomico.Append("<li> " + bloque.Fecha.ToShortDateString() + " - " + prof.Nombre + " " + prof.Apellido + " será el nuevo profesor a cargo del bloque " + bloqueTitulo + " con horario de " + bloque.Horario + " hs. </li>");
        //                            }

        //                        }
        //                    }

        //                    if (hayCambiosProfesorAtomico)
        //                    {
        //                        sbProfesores.Append(sbProfesoresAtomico.ToString());
        //                    }

        //                    var sbActividadesAtomico = new StringBuilder();


        //                    #region Actividades- Horario Bloques
        //                    //Gestiones de cambio de bloque, eliminación de actividades, cambios de horario

        //                    //bool hayCambiosActividadesAtomico = false;
        //                    //List<ModificacionBloque> modificacionesHorarioBloque = _modificacionBloqueManager.GetList(ModificacionBloque.TipoCambioEnum.Horario, bloque);

        //                    //if (envio.GestionesDeCambio.Any(gdc => gdc.IdBloqueSiplac.Equals(bloque.IdSiplac) && gdc.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Bloque) && gdc.Fecha.Date.Equals(DateTime.Now.Date) && gdc.Fecha > envio.FechaEnviado) || modificacionesHorarioBloque.Any(mb => mb.Fecha.Date.Equals(DateTime.Now.Date) && mb.Fecha > envio.FechaEnviado))
        //                    //{
        //                    //    hayCambios = true;
        //                    //    hayCambiosActividades = true;

        //                    //    sbActividades.Append("<li> " + bloque.Fecha.ToShortDateString() + " Se registraron cambios en las actividades del bloque " + bloqueTitulo + " con horario de " + bloque.Horario + "hs.</li>");

        //                    //}

        //                    ////Agregado de actividades, modificación de actividades
        //                    //if (bloque.Actividades.Any(a =>a.EsNueva && a.FechaAlta.Date.Equals(DateTime.Now.Date)))
        //                    //{
        //                    //    hayCambiosActividadesAtomico = true;
        //                    //    var actividades = bloque.Actividades.Where(a => a.EsNueva && a.FechaAlta.Date.Equals(DateTime.Now.Date));
        //                    //    foreach (var a in actividades)
        //                    //    {
        //                    //        sbActividadesAtomico.Append("<li> " + bloque.Fecha.ToShortDateString() + " - Se modificó la actividad " + a.Titulo + " en el bloque " + bloqueTitulo + " con horario de " + bloque.Horario + "hs.</li>");
        //                    //    }
        //                    //}

        //                    //if (hayCambiosActividadesAtomico)
        //                    //{
        //                    //    sbActividades.Append(sbActividadesAtomico.ToString());
        //                    //}
        //                    #endregion

        //                    //modificaciones aulas

        //                    List<ModificacionBloque> modificacionesAulaBloque = _modificacionBloqueManager.GetList(ModificacionBloque.TipoCambioEnum.Aula, bloque);
        //                    if (modificacionesAulaBloque.Any(mb => mb.Fecha.Date.Equals(DateTime.Now.Date) && mb.Fecha > envio.FechaEnviado))
        //                    {
        //                        hayCambios = true;
        //                        hayCambioAula = true;
        //                        sbAulas.Append("<li> " + bloque.Fecha.ToShortDateString() + " - Se modificó el <b>Aula</b> de su programa del bloque " + bloqueTitulo + " con horario de " + bloque.Horario + "hs. </li>");

        //                    }

        //                }

        //                //if (hayCambiosActividades)
        //                //{
        //                //    sbActividades.Append("</ul></br></br>");
        //                //    sb.Append(sbActividades);
        //                //}
        //                if (hayCambiosProfesor)
        //                {
        //                    sbProfesores.Append("</ul></br></br>");
        //                    sb.Append(sbProfesores);
        //                }
        //                if (hayCambioAula)
        //                {
        //                    sbAulas.Append("</ul></br></br>");
        //                    sb.Append(sbAulas);
        //                }

        //                sb.Append("Cualquier duda o consulta no deje de comunicarse con su secretaria de programa. </br></br>");
        //                sb.Append("Cordialmente, La Dirección del Programa ");

        //                //insertar registro de mail en la tabla de notificaciones por cada destinatario del envío con el body armado.
        //                if (hayCambios)
        //                {

        //                    envio.Destinatarios = new DestinatarioManager().GetList(envio);
        //                    foreach (var d in envio.Destinatarios.Where(x => x.Activo))
        //                    {
        //                        _notificacionesManager.AddNotificacionUsuario(d, envio.IdEnvio, sb.ToString());
        //                    }
        //                }
        //                sb = new StringBuilder();

        //            }



        //        }
        //        catch (Exception ex)
        //        {
        //            log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
        //        }
        //        if (Convert.ToBoolean(GetConfigValue(ConfiguracionKey.SCHEDULER_ON)))
        //        {
        //            WindowsServiceSchedler(_timer);
        //        }
        //        else
        //        {
        //            _timer.Interval = ((int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL)) * 60) * 1000);
        //            _timer.Start();

        //        }

        //        #endregion
        //    }

        //    catch (Exception)
        //    {
        //        _timer.Start();

        //    }
        //}

        #endregion

        #region MetodoOriginalRefactor


        public void ProcessFeefoResults()
        {
            #region Process ProcessFeefoResults
           
            _timer.Stop();

            try
            {
                log("Corrió a las: " + DateTime.Now.ToString());

                StringBuilder sb = new StringBuilder();
                StringBuilder sb_EN = new StringBuilder();

                //traer envios en estado enviado
                var envios = _envioManager.GetListEnviado();

                //por cada envio, traer las gestiones de cambio de la fecha, actividades nuevas/modificadas, profesores nuevos/modificados.
                foreach (var envio in envios)
                {
                    //Se establece el valor del Atributo para adaptar las notificaciones de gestiones de cambio
                    //segun corresponda, si tiene campusVirtual o no.
                    _mailManager.IsCampusVirtual = envio.CampusVirtual;

                    envio.Bloques = new BloqueManager().GetList(envio.IdEnvio);
                    envio.GestionesDeCambio = new GestionDeCambioManager().GetList(envio.IdEnvio);
                    var bloquesPorFecha = envio.GetBloquesPorFecha();
                    

                    //español
                    var header = _mailManager.GetHeaderGDC_ES();
                    header = header.Replace("|Programa|", envio.Programa.Trim());
                    if (envio.UnicoModulo){
                        header = header.Replace(" - |Modulo|", "</b>");

                    }

                    header = header.Replace("|Modulo|", envio.Modulo.Trim());
                    header = header.Replace("|UrlFrontEnd|", ((envio.CampusVirtual) ? ConfigurationSettings.AppSettings["URL_CAMPUS_FRONT_END"].ToString() : ConfigurationSettings.AppSettings["URL_FRONT_END"].ToString()));

                    sb.Append(header);

                    //ingles
                    var header_EN = _mailManager.GetHeaderGDC_EN();
                    header_EN = header_EN.Replace("|Programa|", envio.Programa.Trim());
                    if (envio.UnicoModulo){
                        header_EN = header_EN.Replace("- |Modulo|</b> Program", "</b> Program");
                    }

                    header_EN = header_EN.Replace("|Modulo|", envio.Modulo.Trim());
                    header_EN = header_EN.Replace("|UrlFrontEnd|", ((envio.CampusVirtual) ? ConfigurationSettings.AppSettings["URL_CAMPUS_FRONT_END"].ToString() : ConfigurationSettings.AppSettings["URL_FRONT_END"].ToString()));

                    sb_EN.Append(header_EN);


                    bool hayCambios = false;

                    //Iteración agrupada por fecha
                    foreach (var grupoBloques in bloquesPorFecha)
                    {
                        var sbCambiosPorFecha = new StringBuilder();
                        var sbCambiosPorFecha_EN = new StringBuilder();
                        bool hayCambiosPorFecha = false;

                        //español
                        var grupobloques_es = _mailManager.GetBodyGDC_ES("grupobloques");
                        grupobloques_es = grupobloques_es.Replace("|GRUPOBLOQUES|", grupoBloques.Header.ToShortDateString());
                        sbCambiosPorFecha.Append(grupobloques_es);

                        //ingles
                        var grupobloques_en = _mailManager.GetBodyGDC_EN("grupobloques");
                        grupobloques_en = grupobloques_en.Replace("|GRUPOBLOQUES|", grupoBloques.Header.ToShortDateString());
                        sbCambiosPorFecha_EN.Append(grupobloques_en);


                        if (grupoBloques.Header.Date >= DateTime.Now.Date.AddDays(1))
                        {
                            var bloquesPorTurno = this.BuildBloquesPorTurno(grupoBloques.Bloques);

                            //iteración agrupada por turno dentro de la misma fecha
                            foreach (var grupoBloquesPorTurno in bloquesPorTurno)
                            {
                                bool hayCambiosPorTurno = false;
                                var sbCambiosPorTurno = new StringBuilder();
                                var sbCambiosPorTurno_EN = new StringBuilder();


                                //español
                                var bloqueturno_es = _mailManager.GetBodyGDC_ES("bloqueturno");
                                bloqueturno_es = bloqueturno_es.Replace("|BLOQUESTURNO|", grupoBloquesPorTurno.Turno);
                                sbCambiosPorTurno.Append(bloqueturno_es);

                                //ingles
                                var bloqueturno_en = _mailManager.GetBodyGDC_EN("bloqueturno");
                                bloqueturno_en = bloqueturno_en.Replace("|BLOQUESTURNO|", grupoBloquesPorTurno.TurnoEN);
                                sbCambiosPorTurno_EN.Append(bloqueturno_en);

                                sbCambiosPorTurno.Append(_mailManager.GetBodyGDC_ES("htmlbegin"));
                                sbCambiosPorTurno_EN.Append(_mailManager.GetBodyGDC_EN("htmlbegin"));

                                //iteración por bloque
                                foreach (var bloque in grupoBloquesPorTurno.Bloques)
                                {
                                    var bloqueTituloES = GetBloqueTituloES(bloque);
                                    var bloqueTituloEN = GetBloqueTituloEN(bloque);

                                    //GDC MATERIALES
                                    if (envio.GestionesDeCambio.Any(gc => gc.Fecha.Date.Equals(DateTime.Now.Date) && gc.Fecha > envio.FechaEnviado && gc.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Material) && gc.IdBloqueSiplac.Equals(bloque.IdSiplac)))
                                    {
                                        List<GestionDeCambio> gestionesdecambio = envio.GestionesDeCambio.Where(gc => gc.Fecha.Date.Equals(DateTime.Now.Date) && gc.Fecha > envio.FechaEnviado && gc.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Material) && gc.IdBloqueSiplac.Equals(bloque.IdSiplac)).ToList();
                                        hayCambios = true;
                                        hayCambiosPorTurno = true;
                                        hayCambiosPorFecha = true;

                                        foreach (var gdc in gestionesdecambio)
                                        {

                                            List<MaterialCambio> materialesCambio = new MaterialCambioManager().GetList(gdc.IdSiplac);

                                            //si materialescambio.count ==0 es una modificación.

                                            if (materialesCambio.Any(m => m.Agregado) || materialesCambio.Any(m => m.AtributoModificado && m.EnCarpeta))
                                            {
                                                var materiales = materialesCambio.Where(m => m.Agregado || m.EnCarpeta && m.AtributoModificado).ToList();
                                                foreach (var material in materiales)
                                                {
                                                    //español
                                                    var addmaterial_es = _mailManager.GetBodyGDC_ES("addmaterial");
                                                    addmaterial_es = addmaterial_es.Replace("|TITULO|", material.Titulo.Trim());
                                                    addmaterial_es = addmaterial_es.Replace("|BLOQUETITULO|", bloqueTituloES);
                                                    addmaterial_es = addmaterial_es.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                                    sbCambiosPorTurno.Append(addmaterial_es);

                                                    //ingles
                                                    var addmaterial_en = _mailManager.GetBodyGDC_EN("addmaterial");
                                                    addmaterial_en = addmaterial_en.Replace("|TITULO|", material.Titulo.Trim());
                                                    addmaterial_en = addmaterial_en.Replace("|BLOQUETITULO|", bloqueTituloEN);
                                                    addmaterial_en = addmaterial_en.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                                    sbCambiosPorTurno_EN.Append(addmaterial_en);

                                                }

                                            }
                                            if (materialesCambio.Any(m => m.Eliminado))
                                            {
                                                var materiales = materialesCambio.Where(m => m.Eliminado).ToList();
                                                foreach (var material in materiales)
                                                {
                                                    //español
                                                    var removematerial_es = _mailManager.GetBodyGDC_ES("removematerial");
                                                    removematerial_es = removematerial_es.Replace("|TITULO|", material.Titulo.Trim());
                                                    removematerial_es = removematerial_es.Replace("|BLOQUETITULO|", bloqueTituloES);
                                                    removematerial_es = removematerial_es.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                                    sbCambiosPorTurno.Append(removematerial_es);

                                                    //ingles
                                                    var removematerial_en = _mailManager.GetBodyGDC_EN("removematerial");
                                                    removematerial_en = removematerial_en.Replace("|TITULO|", material.Titulo.Trim());
                                                    removematerial_en = removematerial_en.Replace("|BLOQUETITULO|", bloqueTituloEN);
                                                    removematerial_en = removematerial_en.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                                    sbCambiosPorTurno_EN.Append(removematerial_en);
                                                }
                                            }

                                            if (materialesCambio.Any(m => m.AtributoModificado && !m.EnCarpeta))
                                            {
                                                var materiales = materialesCambio.Where(m => m.AtributoModificado && !m.EnCarpeta).ToList();
                                                foreach (var material in materiales)
                                                {

                                                    //español
                                                    var atributo_es = _mailManager.GetBodyGDC_ES("atributo");
                                                    atributo_es = atributo_es.Replace("|TITULO|", material.Titulo.Trim());
                                                    atributo_es = atributo_es.Replace("|BLOQUETITULO|", bloqueTituloES);
                                                    atributo_es = atributo_es.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                                    sbCambiosPorTurno.Append(atributo_es);

                                                    //ingles
                                                    var atributo_en = _mailManager.GetBodyGDC_EN("atributo");
                                                    atributo_en = atributo_en.Replace("|TITULO|", material.Titulo.Trim());
                                                    atributo_en = atributo_en.Replace("|BLOQUETITULO|", bloqueTituloEN);
                                                    atributo_en = atributo_en.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                                    sbCambiosPorTurno_EN.Append(atributo_en);
                                                }
                                            }

                                        }
                                    }

                                    //MODIFICACIÓN DE HORARIO DE BLOQUE y GDC BLOQUE
                                    List<ModificacionBloque> modificacionesHorarioBloque = _modificacionBloqueManager.GetList(ModificacionBloque.TipoCambioEnum.Horario, bloque);
                                    if (envio.GestionesDeCambio.Any(gdc => gdc.IdBloqueSiplac.Equals(bloque.IdSiplac) && gdc.IdSiplac != 0 && gdc.TipoGC.Equals(GestionDeCambio.TipoGestionCambio.Bloque) && gdc.Fecha.Date.Equals(DateTime.Now.Date) && gdc.Fecha > envio.FechaEnviado) || modificacionesHorarioBloque.Any(mb => mb.Fecha.Date.Equals(DateTime.Now.Date) && mb.Fecha > envio.FechaEnviado))
                                    {
                                        hayCambios = true;
                                        hayCambiosPorTurno = true;
                                        hayCambiosPorFecha = true;

                                        //español
                                        var actividades_es = _mailManager.GetBodyGDC_ES("actividades");
                                        actividades_es = actividades_es.Replace("|BLOQUETITULO|", bloqueTituloES);
                                        actividades_es = actividades_es.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                        sbCambiosPorTurno.Append(actividades_es);

                                        //ingles
                                        var actividades_en = _mailManager.GetBodyGDC_EN("actividades");
                                        actividades_en = actividades_en.Replace("|BLOQUETITULO|", bloqueTituloEN);
                                        actividades_en = actividades_en.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                        sbCambiosPorTurno_EN.Append(actividades_en);
                                    }

                                    //PROFESORES
                                    var listProfesoresModificados = new List<Profesor>();
                                    List<Profesor> listProfesoresBloque = bloque.Actividades.SelectMany(a => a.Profesores).ToList();
                                    var profesores = listProfesoresBloque.OrderBy(prof => prof.Apellido).ThenBy(prof => prof.FechaAlta).GroupBy(pr => new { pr.Nombre, pr.Apellido, pr.Titulo }).Select(g => g.First());

                                    foreach (var p in profesores)
                                    {
                                        if (p.EsNuevo && p.FechaAlta.Date.Equals(DateTime.Now.Date))
                                        {
                                            hayCambios = true;
                                            hayCambiosPorTurno = true;
                                            hayCambiosPorFecha = true;

                                            //español
                                            var profesores_es = _mailManager.GetBodyGDC_ES("profesores");
                                            profesores_es = profesores_es.Replace("|NOMBREPROFESOR|", p.Nombre + " " + p.Apellido);
                                            profesores_es = profesores_es.Replace("|BLOQUETITULO|", bloqueTituloES);
                                            profesores_es = profesores_es.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                            sbCambiosPorTurno.Append(profesores_es);

                                            //ingles
                                            var profesores_en = _mailManager.GetBodyGDC_EN("profesores");
                                            profesores_en = profesores_en.Replace("|NOMBREPROFESOR|", p.Nombre + " " + p.Apellido);
                                            profesores_en = profesores_en.Replace("|BLOQUETITULO|", bloqueTituloEN);
                                            profesores_en = profesores_en.Replace("|BLOQUEHORARIO|", bloque.Horario);
                                            sbCambiosPorTurno_EN.Append(profesores_en);
                                        }
                                    }

                                }

                                sbCambiosPorTurno.Append(_mailManager.GetBodyGDC_ES("htmlend"));
                                sbCambiosPorTurno_EN.Append(_mailManager.GetBodyGDC_EN("htmlend"));

                                if (hayCambiosPorTurno)
                                {
                                    sbCambiosPorFecha.Append(sbCambiosPorTurno);
                                    sbCambiosPorFecha_EN.Append(sbCambiosPorTurno_EN);
                                }

                            }

                        }

                        if (hayCambiosPorFecha)
                        {
                            sb.Append(sbCambiosPorFecha);
                            sb_EN.Append(sbCambiosPorFecha_EN);
                        }
                    }

                    var footer_es = _mailManager.GetFooterGDC_ES();
                    var footer_EN = _mailManager.GetFooterGDC_EN();
                  
                    if (envio.TipoPrograma.ToUpper().Equals("EMBA"))
                    {
                        footer_es = footer_es.Replace("|PUESTO|", "Ejecutiva del Programa");
                        footer_EN = footer_EN.Replace("|PUESTO|", "Program's Executive");
                    }
                    else
                    {
                        footer_es = footer_es.Replace("|PUESTO|", "Asistente del Programa");
                        footer_EN = footer_EN.Replace("|PUESTO|", "Program's Assistant");
                    }  
                  
                    sb.Append(footer_es);
                    sb_EN.Append(footer_EN);

                    //insertar registro de mail en la tabla de notificaciones por cada destinatario del envío con el body armado.
                    if (hayCambios)
                    {
                        sb.Append(sb_EN.ToString());
                        envio.Destinatarios = new DestinatarioManager().GetListPersistidos(envio);
                        foreach (var d in envio.Destinatarios.Where(x => x.Activo))
                        {
                            _notificacionesManager.AddNotificacionUsuario(d, envio.IdEnvio, sb.ToString());
                        }
                    }
                    sb = new StringBuilder();
                    sb_EN = new StringBuilder();
                }

            }
            catch (Exception ex)
            {
                log(ex.Message + " -- StackTrace: >> " + ex.StackTrace + "  -- Target: >> " + ex.TargetSite);
            }
            WindowsServiceSchedler(_timer);

            #endregion
        }

        void _timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                ProcessFeefoResults();
            }
            catch (Exception)
            {
                _timer.Start();

            }
        }

        #endregion

        //RR:Sobrecarga del método para poder debuggear y que no tome el scheduler. Para debug, descomentar este método.
        #region MetodoDebug
        void _timer_Elapsed(object sender)
        {
            try
            {
                ProcessFeefoResults();
            }

            catch (Exception)
            {
                _timer.Start();

            }
        }

        #endregion

        private static void WindowsServiceSchedler(System.Timers.Timer _timer)
        {
            string _runweekly = Convert.ToString(ConfigurationSettings.AppSettings["Weekly"]);
            string _weeklyeventTriggerTime = Convert.ToString(ConfigurationSettings.AppSettings["WeeklyeventTriggerTime"]);
            string _dayOfWeek = Convert.ToString(ConfigurationSettings.AppSettings["DayOfWeek"]);
            DayOfWeek MyDays = (DayOfWeek)DayOfWeek.Parse(typeof(DayOfWeek), _dayOfWeek);
            string _DailyEventTriggerTime = Convert.ToString(ConfigurationSettings.AppSettings["DailyEventTriggerTime"]);
            Scheduler sch = new Scheduler("Notificaciones_GDC");
            if (_runweekly == "true")
            {

                sch.ScheduleWeekly(MyDays, _weeklyeventTriggerTime, _timer);
            }
            else
            {
                sch.ScheduleDaily(_DailyEventTriggerTime, _timer);
            }
        }

        /// <summary>
        /// Registra el mensage en el archivo log
        /// </summary>
        /// <param name="message"></param>
        void log(string message)
        {
            if (_valorUltimoError.Equals(message) && (DateTime.Now - _ultimoLog).Minutes < int.Parse(GetConfigValue(ConfiguracionKey.INTERVAL_LOG)))
                return;

            _valorUltimoError = message;
            _ultimoLog = DateTime.Now;

            string LOG_PATH = GetConfigValue(ConfiguracionKey.PATH_LOG);
            message = string.Format("[Fecha Hora:{0}]\n Message:{1}\n", DateTime.Now.ToString(), message);
            if (File.Exists(LOG_PATH))
            {
                StreamReader _stRead = new StreamReader(LOG_PATH);
                IList<string> _str = new List<string>();
                string _linea;
                while ((_linea = _stRead.ReadLine()) != null)
                    _str.Add(_linea);

                _stRead.Close();

                StreamWriter _writerFile = new StreamWriter(LOG_PATH);
                foreach (string _s in _str)
                    _writerFile.WriteLine(_s);

                _writerFile.WriteLine(message);
                _writerFile.Close();
            }
            else
            {
                TextWriter _sr = new StreamWriter(LOG_PATH);
                _sr.WriteLine(message);
                _sr.Close();
            }

        }

        string GetConfigValue(ConfiguracionKey value)
        {
            return ConfigurationSettings.AppSettings[value.ToString()];
        }

        /// <summary>
        /// Enumera las key del webConfig
        /// </summary>
        enum ConfiguracionKey
        {
            INTERVAL,
            INTERVAL_LOG,
            PATH_LOG,
            SCHEDULER_ON

        }

        private string GetBloqueTituloES(Bloque b)
        {
            if ((String.IsNullOrEmpty(b.Titulo) || b.Titulo.Equals(b.IdBloque.ToString())))
            {
                if (String.IsNullOrEmpty(b.Materia))
                {
                    var a = b.Actividades.FirstOrDefault();
                    if (a != null)
                    {
                        return a.Titulo;
                    }
                    else
                    {
                        return _mailManager.GetBodyGDC_ES("bloquesintitulo");
                    }
                }
                else
                {
                    return b.Materia;
                }
            }
            else
            {
                return b.Titulo;
            }
        }

        private string GetBloqueTituloEN(Bloque b)
        {
            if ((String.IsNullOrEmpty(b.Titulo) || b.Titulo.Equals(b.IdBloque.ToString())))
            {
                if (String.IsNullOrEmpty(b.Materia))
                {
                    var a = b.Actividades.FirstOrDefault();
                    if (a != null)
                    {
                        return a.Titulo;
                    }
                    else
                    {
                        return _mailManager.GetBodyGDC_EN("bloquesintitulo");
                    }
                }
                else
                {
                    return b.Materia;
                }
            }
            else
            {
                return b.Titulo;
            }
        }

        public List<BloquePorTurno> BuildBloquesPorTurno(List<Bloque> bloques)
        {
            var bloquesMañana = new BloquePorTurno();
            var bloquesTarde = new BloquePorTurno();
            var bloquesNoche = new BloquePorTurno();

            bloquesMañana.Turno     = _mailManager.GetBodyGDC_ES("turnomanana");
            bloquesTarde.Turno      = _mailManager.GetBodyGDC_ES("turnotarde");
            bloquesNoche.Turno      = _mailManager.GetBodyGDC_ES("turnonoche");

            bloquesMañana.TurnoEN   = _mailManager.GetBodyGDC_EN("turnomanana");
            bloquesTarde.TurnoEN    = _mailManager.GetBodyGDC_EN("turnotarde");
            bloquesNoche.TurnoEN    = _mailManager.GetBodyGDC_EN("turnonoche");

            List<BloquePorTurno> bloquesPorTurnoList = new List<BloquePorTurno>();

            foreach (var bloqueHorario in bloques.OrderBy(bli => bli.Turno))
            {

                string[] horaInicioSplit = bloqueHorario.Horario.Split('-');
                var horaInicio = Convert.ToDateTime(horaInicioSplit[0]);
                var hora = new TimeSpan(horaInicio.Hour, horaInicio.Minute, horaInicio.Second);

                if (hora < LIMITE_MAÑANA)
                {
                    bloquesMañana.Bloques.Add(bloqueHorario);
                }
                else if (hora < LIMITE_TARDE)
                {
                    bloquesTarde.Bloques.Add(bloqueHorario);
                }
                else
                {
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

        
    }
}
