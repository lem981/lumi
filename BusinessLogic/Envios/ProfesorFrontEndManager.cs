using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;

namespace Lumini.BusinessLogic.Envios
{
    class ProfesorFrontEndManager
    {
        private ProfesorDataAccess _profesorDataAccess = new ProfesorDataAccess();

        public List<ProfesorFrontEnd> GetList(int IdBloque,int IdEnvio)
        {
            List<ProfesorFrontEnd> profesoresFrontEnd = new List<ProfesorFrontEnd>();
            List < Profesor >  profesores = this._profesorDataAccess.GetList(IdBloque,IdEnvio);
            PacDataAccess profesorID = new PacDataAccess();
            foreach (var p in profesores)
            {
                var pf = new ProfesorFrontEnd();
                pf.Apellido = p.Apellido;
                pf.Nombre = p.Nombre;
                pf.Titulo = p.Titulo;
                pf.EsNuevo = p.EsNuevo;
                pf.FechaAlta = p.FechaAlta;
                pf.IdProfesor = p.IdProfesor;
                pf.Dedicacion = p.Dedicacion;
                pf.IDurl = profesorID.ObtenerIdProfesorBackend(p.IdSiplac);
                profesoresFrontEnd.Add(pf);
            }

            return profesoresFrontEnd;

        }

    }   
    
}
