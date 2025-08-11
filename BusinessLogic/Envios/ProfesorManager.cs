using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using System.Data;
using Lumini.DataAccess.Envios;

namespace Lumini.BusinessLogic.Envios
{
    public class ProfesorManager
    {
        private ProfesorDataAccess _profesorDataAccess = new ProfesorDataAccess();
        private string documentoFile = @"C:\Documentos de profesores\";

        /// <summary>
        /// Retorna un objeto <see cref="Profesor"/>, segun su primary key.
        /// </summary>
        /// <param name="profesor">El atributo Profesor del objeto <see cref="Profesor" /></param>
        /// <returns>Un objeto <see cref="Profesor"/>.</returns>
        public Profesor Get(Profesor profesor)
        {
            return this._profesorDataAccess.Get(profesor);
        }

        public List<Profesor> GetList(Actividad actividad)
        {
            return this._profesorDataAccess.GetList(actividad);
        }

        public List<Profesor> GetList(int idBloque,int idEnvio)
        {
            return this._profesorDataAccess.GetList(idBloque,idEnvio);
        }

        public void InsertOrUpdate(Profesor profesor)
        {
            if (profesor.IdProfesor != -1)
            {
                if (profesor.Modified)
                    this._profesorDataAccess.Update(profesor);
            }
            else
            {
                int id = this._profesorDataAccess.Insert(profesor);
                new ReflectionManager().setId(profesor, "IdProfesor", id);
            }
            profesor.SetUnModified();
        }

        /// <summary>
        /// Elimina un objeto <see cref="ProfesorPedido"/> de la base de datos segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="ProfesorPedido" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._profesorDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        public void EliminarPorfesores(int idEnvio)
        {
            this._profesorDataAccess.EliminarPorfesores(idEnvio);

        }
    }
}
