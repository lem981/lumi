using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    public class UsuarioCPGDManager: BusinessLogicComponent
    {
        /// <summary>
        /// Retorna el objeto UsuarioCPGD correspondiente al id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public UsuarioCPGD Get(int id)
        {
            return (new UsuarioCPGDDataAccess()).Get(id);
        }

        /// <summary>
        /// Retorna la lista de UsuariosCPGD
        /// </summary>
        /// <returns></returns>
        public List<UsuarioCPGD> GetList()
        {
            return (new UsuarioCPGDDataAccess()).GetList();
        }

        /// <summary>
        /// Retorna el listado de usuario importados de excel
        /// </summary>
        /// <param name="documentName"></param>
        /// <returns></returns>
        public List<UsuarioCPGD> GetByExcel(string documentName)
        {
            return (new UsuarioCPGDDataAccess()).GetUsuarioByExcel(documentName);
        }

        /// <summary>
        /// Persiste el UsuarioCPGD
        /// </summary>
        /// <param name="usuarioCPGD"></param>
        public void Insert(UsuarioCPGD usuarioCPGD)
        {
            (new UsuarioCPGDDataAccess()).Insert(usuarioCPGD);
        }
    }
}
