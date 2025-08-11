using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;
using System.Data;

namespace Lumini.BusinessLogic.Envios
{
    public class ActividadManager
    {

        private ActividadDataAccess _actividadDataAccess = new ActividadDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="Actividad"/>, segun suactividad
        /// </summary>
        /// <param name="actividad">El objeto actividad <see cref="Actividad" /></param>
        /// <returns>Un objeto <see cref="Actividad"/>.</returns>
        public Actividad Get(Actividad actividad)
        {
            Actividad a = _actividadDataAccess.Get(actividad);
            a.Materiales = new MaterialManager().GetList(a);
            a.Materiales.AddRange(new MaterialAdjuntoManager().GetList(a));

            return a;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="bloque">bloque al que pertenecen las actividades</param>
        /// <returns></returns>
        public List<Actividad> GetList(Bloque bloque)
        {
            List<Actividad> actividades = this._actividadDataAccess.GetList(bloque);

            if (actividades == null)
                return null;

            var mm = new MaterialManager();
            var pm = new ProfesorManager();
            foreach (Actividad a in actividades)
            {
                a.Materiales = mm.GetList(a);
                a.Profesores = pm.GetList(a);
            }

            //var mam = new MaterialAdjuntoManager();
            //foreach (Actividad a in actividades)
            //    a.Materiales = a.Materiales.Concat(mam.GetList(a)).ToList<Material>();

            return actividades; 
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Actividad"/> en la base de datos.
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="actividad">El objeto <see cref="Actividad"/> a actualizar.</param>
        public void InsertOrUpdate(Actividad actividad)
        {
            if (actividad.IdActividad != -1)
            {
                if (actividad.EnEliminacion) {
                    this.Delete(actividad);
                }
                else if (actividad.Modified)
                    this._actividadDataAccess.Update(actividad);
            }
            else
            {
                int id = this._actividadDataAccess.Insert(actividad);
                new ReflectionManager().setIdInAllElements(actividad, "IdActividad", id);
            }

            var mm = new MaterialManager();
            actividad.Materiales.ForEach(m => mm.InsertOrUpdate(m));
            actividad.Materiales.FindAll(m => m.EnEliminacion).ForEach(m => mm.Delete(m));

            var pm = new ProfesorManager();
            actividad.Profesores.ForEach( p => pm.InsertOrUpdate(p));
            actividad.Profesores.FindAll(p => p.EnEliminacion).ForEach(p => pm.Delete(p.IdProfesor));

            actividad.SetUnModified();
        }

        /// <summary>
        /// Elimina un objeto <see cref="ActividadPedido"/> de la base de datos segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto</param>
        public void Delete(Actividad actividad)
        {
            var mm = new MaterialManager();
            actividad.Materiales.ForEach(m => mm.Delete(m));

            var pm = new ProfesorManager();
            actividad.Profesores.ForEach(p => pm.Delete(p.IdProfesor));

            int rowsAffected = this._actividadDataAccess.Delete(actividad.IdActividad);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }


    }
}
