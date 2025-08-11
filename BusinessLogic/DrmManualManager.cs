using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    public class DrmManualManager
    {

        public DRM_Manual_Documentos Get(int id)
        {
            return (new DataAccess.DrmManualDocumentosDataAccess()).Get(id);
        }


        /// <summary>
        /// Persiste el objeto DRM_Manual_documentos
        /// </summary>
        /// <param name="entity"></param>
        public void insert(DRM_Manual_Documentos entity)
        {
            (new DataAccess.DrmManualDocumentosDataAccess()).Insert(entity);
        }
    }
}
