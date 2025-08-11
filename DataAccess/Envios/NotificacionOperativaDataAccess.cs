using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using QServices.ComponentLibrary.Collections.Adapters;
using Microsoft.Practices.EnterpriseLibrary.Data;
using System.Data;

namespace Lumini.DataAccess.Envios
{
    public class NotificacionOperativaDataAccess : Lumini.BusinessEntities.DataAccessComponent
    {
        private EntityAdapter<NotificacionOperativa> _adapter = new EntityAdapter<NotificacionOperativa>();

        private static PropertyMappingCollection MappingNotificacionOperativa()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("IdEnvio", "IdEnvio");
            mappings.Add("IdDestinatario", "IdDestinatario");
            mappings.Add("FechaAlta", "FechaAlta");
            mappings.Add("FechaUltimaNotificacion", "FechaUltimaNotificacion");
            mappings.Add("BodyMail", "BodyMail");
            mappings.Add("ExisteAD", "ExisteAD");
            mappings.Add("PasswordValida", "PasswordValida");
            mappings.Add("MailValido", "MailValido");
            mappings.Add("DestinatariosValidos", "DestinatariosValidos");
            mappings.Add("Activa", "Activa");
            
            return mappings;
        }

        public DataSet GetPendientes()
        {
            Database _db = DatabaseFactory.CreateDatabase();
            DataSet result = new DataSet();
            using (DataSet dset = _db.ExecuteDataSet("Envio_Notificacion_Operativa_GetPendientes_sp"))
            {
                result = dset;
            }
            return result;
        }

        public NotificacionOperativa Get(int id)
        {
            NotificacionOperativa notificacionOperativa = new NotificacionOperativa();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Notificacion_Operativa_Get_sp", id, DBNull.Value))
            {
                notificacionOperativa = (NotificacionOperativa)this._adapter.ExecuteOne(reader, MappingNotificacionOperativa());
            }
            return notificacionOperativa;
        }

        public NotificacionOperativa ObetenerPorDestinatario(Destinatario destinatario)
        {
            NotificacionOperativa notificacionOperativa = new NotificacionOperativa();
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Envio_Notificacion_Operativa_Get_sp", DBNull.Value, destinatario.IdDestinatario))
            {
                notificacionOperativa = (NotificacionOperativa)this._adapter.ExecuteOne(reader, MappingNotificacionOperativa());
            }
            return notificacionOperativa;
        }


        public int Insert(NotificacionOperativa notificacionOperativa)
        {
            Database db = DatabaseFactory.CreateDatabase();
            var ultimoIdentity = db.ExecuteScalar("Envio_Notificacion_Operativa_Ins_sp", notificacionOperativa.IdEnvio, notificacionOperativa.IdDestinatario, notificacionOperativa.FechaAlta, notificacionOperativa.FechaUltimaNotificacion, notificacionOperativa.BodyMail, notificacionOperativa.ExisteAD, notificacionOperativa.PasswordValida, notificacionOperativa.MailValido, notificacionOperativa.DestinatariosValidos);
            return Convert.ToInt32(ultimoIdentity);
        }

        public void Update(NotificacionOperativa notificacionOperativa)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Notificacion_Operativa_Upd_sp", notificacionOperativa.Id, notificacionOperativa.IdEnvio, notificacionOperativa.IdDestinatario, notificacionOperativa.FechaAlta, notificacionOperativa.FechaUltimaNotificacion, notificacionOperativa.BodyMail, notificacionOperativa.ExisteAD, notificacionOperativa.PasswordValida, notificacionOperativa.MailValido, notificacionOperativa.DestinatariosValidos, notificacionOperativa.Activa);
        }

        public void Delete(NotificacionOperativa notificacionOperativa)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteScalar("Envio_Notificacion_Operativa_Del_sp", notificacionOperativa.Id);
        }

        public void ActualizarEnvioNotificacion(int id, string bodyMail)
        {
            Database _db = DatabaseFactory.CreateDatabase();
            _db.ExecuteNonQuery("Envio_Notificacion_Operativa_Enviada_Upd_Sp", id, bodyMail);
        }
    }
}
