using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.CRMProgramaWs;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data.SqlClient;

namespace Lumini.DataAccess.Envios
{
    public class CrmProgramaDataAccess
    {
        private InterfaceCVSoapClient CrmProgramaWs = new InterfaceCVSoapClient();

        public Participante[] GetParticipantesByProgramaId(int idPrograma)
        {
            Database db = DatabaseFactory.CreateDatabase();
            using (var programaEdicion = (SqlDataReader)db.ExecuteReader("Envio_ProgramaEdicion_Get_sp", idPrograma.ToString()))
            {
                if (programaEdicion.Read())
                    return CrmProgramaWs.GetParticipantesByProgramaId(programaEdicion["IdExterno"].ToString());
                return null;
            }
        }
    }
}
