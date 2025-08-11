using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Notificaciones Manager
    /// </summary>
    public class EncriptacionesManager
    {

        /// <summary>
        /// Retorna la entidad de Encriptaciones
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Encriptaciones Get(int id)
        {
            return (new EncriptacionesDataAccess()).Get(id);
        }

        /// <summary>
        /// Retorna la lista de Encriptaciones
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetList()
        {
            return (new EncriptacionesDataAccess()).GetList();
        }

        /// <summary>
        /// Retorna la lista de Encriptaciones pendientes de OPN
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetOPNpendientes()
        {
            return (new EncriptacionesDataAccess()).GetOPNpendientes();
        }

        /// <summary>
        /// Retorna la lista de Encriptaciones pendientes de PDF
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetPDFpendientes()
        {
            return (new EncriptacionesDataAccess()).GetPDFpendientes();
        }

        /// <summary>
        /// Retorna la lista de Encriptaciones pendientes de PDF y de OPN
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetAllpendientes()
        {
            return (new EncriptacionesDataAccess()).GetAllpendientes();
        }


        /// <summary>
        /// Persisto la Encriptacion
        /// </summary>
        /// <param name="nObject"></param>
        public void Insert(Encriptaciones nObject)
        {
            (new EncriptacionesDataAccess()).Insert(nObject);
        }
        

        /// <summary>
        /// Actualizo la Encriptacion, marcando el PDF como generado
        /// </summary>
        /// <param name="nObject"></param>
        public void ActualizarEstadoPDF(Encriptaciones nObject)
        {
            (new EncriptacionesDataAccess()).ActualizarEstadoPDF(nObject);
        }

        /// <summary>
        /// Actualizo la Encriptacion, marcando el OPN como generado
        /// </summary>
        /// <param name="nObject"></param>
        public void ActualizarEstadoOPN(Encriptaciones nObject)
        {
            (new EncriptacionesDataAccess()).ActualizarEstadoOPN(nObject);
        }
    }
}
