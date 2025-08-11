using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;
using System.Transactions;
using Lumini.Common;
using Lumini.BusinessLogic.Security;
using Lumini.DataAccess.PAC_Ws;

namespace Lumini.BusinessLogic.Envios
{
    public class CrmManager
    {
        private static DestinatarioManager _destinatarioManager = new DestinatarioManager();

        public List<Destinatario> GetParticipantesByProgramaId(int idPrograma)
        {
            var destinatarios = new List<Destinatario>();
            return GetParticipantesByProgramaId(idPrograma, destinatarios);
        }

        public List<Destinatario> GetParticipantesByProgramaId(int idPrograma, List<Destinatario> destinatarios)
        {
            var participantes = new CrmProgramaDataAccess().GetParticipantesByProgramaId(idPrograma);
            
            if (participantes == null)
                return destinatarios;
            AgregarNuevosDestinatarios(destinatarios, participantes);
            MarcarDestinatariosEliminados(destinatarios, participantes);
            return destinatarios;
        }

        private static void AgregarNuevosDestinatarios(List<Destinatario> destinatarios, DataAccess.CRMProgramaWs.Participante[] participantes)
        {
            foreach (var participante in participantes)
            {
                if (!destinatarios.FindAll(d => d.IdSiebel != null).Exists(d => d.IdSiebel.Equals(participante.idSiebel) || (participante.numero_doc != string.Empty && d.Documento.Equals(participante.numero_doc) && d.TipoDocumento.Equals(participante.tipo_doc))))
                {
                    var destinatario = new Destinatario();
                    ActualizarPropiedades(participante, destinatario);
                    destinatario.Activo = true;
                    destinatarios.Add(destinatario);
                }
                else
                {
                    var destinatario = destinatarios.FindAll(d => d.IdSiebel != null).Find(d => d.IdSiebel.Equals(participante.idSiebel) /*|| d.Documento.Equals(participante.numero_doc) && d.TipoDocumento.Equals(participante.tipo_doc)*/);
                    if (destinatario != null)
                    {
                        var oldPassword = destinatario.Password;
                        ActualizarPropiedades(participante, destinatario);

                        //La password del usuario está basada en el número de Documento del participante, con lo cual, se cambia es
                        //documento tambien cambia la password y por ese motivo se eliminan las credenciales guardadas con el número
                        //viejo.
                        if (oldPassword != null && destinatario.Password != oldPassword)
                            _destinatarioManager.EliminarCredenciales(destinatario);

                    }
                }
            }
        }

        private static string EncryptPassword(string password)
        {
            if (!string.IsNullOrEmpty(password))
                return Common.Encryptation.Encrypt(password);
            else
                return password;
        }

        private static void ActualizarPropiedades(DataAccess.CRMProgramaWs.Participante participante, Destinatario destinatario)
        {
            if (participante.tipo_doc.ToUpper().Equals("DNI"))
                participante.numero_doc = participante.numero_doc.Replace(".", "").Trim();

            destinatario.Apellido = participante.apellido.Trim();
            destinatario.EMail = participante.email.Trim();
            new ReflectionManager().setId(destinatario, "Documento", participante.numero_doc);
            new ReflectionManager().setId(destinatario, "TipoDocumento", participante.tipo_doc.Trim());
            destinatario.Nombre = participante.nombre.Trim();
            destinatario.SegundoNombre = participante.segundo_nombre.Trim();
            destinatario.IdSiebel = participante.idSiebel;
            destinatario.EsOrigenCRM = true;
            destinatario.EmailVerificado = false;
            destinatario.Password = EncryptPassword(SecurityManager.GenerarPassword(destinatario.Nombre, destinatario.Documento.Trim()));
            destinatario.Equipo = participante.equipo;

        }

        public List<Destinatario> GetParticipanteByMatId(string idMateria, int edicion)
        {
            var destinatarios = new List<Destinatario>();
            return GetParticipanteByMatId(idMateria, edicion, destinatarios);
        }

        public List<Destinatario> GetParticipanteByMatId(string idMateria, int edicion, List<Destinatario> destinatarios)
        {
            var participantes = new CrmMateriaDataAccess().GetParticipanteByMatId(idMateria, edicion);

            if (participantes == null)
                return destinatarios;

            AgregarNuevosDestinatarios(destinatarios, participantes);
            MarcarDestinatariosEliminados(destinatarios, participantes);
            return destinatarios;
        }

        private static void AgregarNuevosDestinatarios(List<Destinatario> destinatarios, DataAccess.CRMMateriaWs.Participante[] participantes)
        {
            foreach (var participante in participantes)
            {
                if (!destinatarios.FindAll(d => d.IdSiebel != null).Exists(d => d.IdSiebel.Equals(participante.idSiebel)))
                {
                    var destinatario = new Destinatario();
                    ActualizarPorpiedades(participante, destinatario);
                    destinatario.Activo = true;
                    destinatarios.Add(destinatario);
                }
                else
                {
                    var destinatario = destinatarios.FindAll(d => d.IdSiebel != null).Find(d => d.IdSiebel.Equals(participante.idSiebel));
                    if (destinatario != null)
                    {
                        ActualizarPorpiedades(participante, destinatario);
                    }
                }
            }
        }

        private static void ActualizarPorpiedades(DataAccess.CRMMateriaWs.Participante participante, Destinatario destinatario)
        {
            if (participante.tipo_doc.ToUpper().Equals("DNI"))
                participante.numero_doc = participante.numero_doc.ToString().Replace(".", "");

            destinatario.Apellido = participante.apellido;
            destinatario.EMail = participante.email;
            new ReflectionManager().setId(destinatario, "Documento", participante.numero_doc.ToString());
            new ReflectionManager().setId(destinatario, "TipoDocumento", participante.tipo_doc);
            destinatario.Nombre = participante.nombre;
            destinatario.SegundoNombre = participante.segundo_nombre;
            destinatario.IdSiebel = participante.idSiebel;
            destinatario.EsOrigenCRM = true;
            destinatario.EmailVerificado = true;
        }

        private static void MarcarDestinatariosEliminados(List<Destinatario> destinatarios, DataAccess.CRMMateriaWs.Participante[] participantes)
        {
            var participantesList = participantes.ToList();
            foreach (var destinatario in destinatarios)
                if (! participantesList.Exists(p => p.idSiebel.Equals(destinatario.IdSiebel)) && destinatario.EsOrigenCRM)
                    destinatario.EnEliminacion = true;
        }

        private static void MarcarDestinatariosEliminados(List<Destinatario> destinatarios, DataAccess.CRMProgramaWs.Participante[] participantes)
        {
            var participantesList = participantes.ToList();
            foreach (var destinatario in destinatarios)
                if (!participantesList.Exists(p => p.idSiebel.Equals(destinatario.IdSiebel)) && destinatario.EsOrigenCRM)
                    destinatario.EnEliminacion = true;
        }

    }
}
