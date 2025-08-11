using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using Lumini;
using Lumini.BusinessEntities;


namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Contiene las validacion de Persona
    /// </summary>
    public class PersonaValidationLogic: BusinessLogicComponent
    {
        Persona _maEntity = new Persona();

        /// <summary>
        /// Aplica las reglas de validación antes de enviar los datos a la base
        /// </summary>
        /// <param name="objects"></param>
        public void ValidationLogic(Persona objects)
        {
            _maEntity = objects;
            ValidarProcedencia();
        }

        /// <summary>
        /// Este metodo valida, según el campo EsAcademico, si es correcta la procedencia
        /// </summary>
        /// <param name="persona"></param>
        void ValidarProcedencia()
        {
            if (_maEntity.Academico)
            {
                var _result = from O in (new OrigenManejador()).GetList()
                              where O.Descripcion.Equals(_maEntity.Procedencia)
                              select O;

                if (_result.Count() == 0)
                    throw new Exception("El campo Procedencia debe coincidir con un Origen");
            }
        }

    }
}
