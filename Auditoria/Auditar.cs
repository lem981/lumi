using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Auditoria
{
    public class Auditar
    {
        /// <summary>
        /// Audita la diferencias entre dos objetos del mismo tipo
        /// </summary>
        /// <param name="entity1"></param>
        /// <param name="entity2"></param>
        public static void AuditarObject(object entityNueva, object entityPersistente, string usuario, string usuarioNT)
        {
            try
            {
                AuditoriaLogic._fechaEdicion = DateTime.Now;
                //validar object type
                AuditoriaLogic.CompararTipos(entityNueva, entityPersistente);

                //obtener diferencias
                AuditoriaLogic.CompararDataObject(entityNueva, entityPersistente,usuario, usuarioNT);

                //save auditoria
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Audito por listas
        /// </summary>
        /// <param name="listEntityNueva"></param>
        /// <param name="listEntityPersistente"></param>
        /// <param name="objectOwner"></param>
        public static void AuditarList(List<object> listEntityNueva, List<object> listEntityPersistente, object objectOwner, string usuario, string usuarioNT)
        {
            AuditoriaLogic.CompararDataObject(listEntityNueva, listEntityPersistente, objectOwner,usuario, usuarioNT);
        }
    }
}
                                                                                                               