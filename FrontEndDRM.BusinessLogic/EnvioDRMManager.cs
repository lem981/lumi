using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using FrontEndDRM.BusinessLogic.MaterialDRM_WS;
using FrontEndDRM.Entities;
using AutoMapper;

namespace FrontEndDRM.BusinessLogic
{
     
    public class EnvioDRMManager
    {
        private MaterialDRMSoapClient _service = new MaterialDRMSoapClient();


        public enum EstadoDRMEnvio
        {
            EnRevision = 1,
            AprobacionSolicitada = 2,
            Rechazado = 3,
            Eliminado = 6,
            Enviado = 7,
            Aprobado = 9
        }


        public List<FrontEndDRM.Entities.EnvioDRMFrontEnd> GetAllEnviosDRM(string username)
        {
            List<FrontEndDRM.Entities.EnvioDRMFrontEnd> envios  = new List<FrontEndDRM.Entities.EnvioDRMFrontEnd>();

            try
            {
                if (username == System.Configuration.ConfigurationSettings.AppSettings["USUARIO_CALIDAD"].ToString().ToLower() + System.Configuration.ConfigurationSettings.AppSettings["MAIL_NOTIFICACION_DOMINIO"].ToString().ToLower())
                    envios = _service.GetAllEnviosDRM(username).Where(e => e.IdEstado == (int)EstadoDRMEnvio.AprobacionSolicitada || e.IdEstado == (int)EstadoDRMEnvio.Aprobado || e.IdEstado == (int)EstadoDRMEnvio.Enviado).Select(Mapper.DynamicMap<FrontEndDRM.Entities.EnvioDRMFrontEnd>).ToList();
                else
                    envios = _service.GetAllEnviosDRM(username).Where(e => e.IdEstado == (int)EstadoDRMEnvio.Enviado).Select(Mapper.DynamicMap<FrontEndDRM.Entities.EnvioDRMFrontEnd>).ToList();


                envios.ForEach(e => e.Materiales       = _service.GetEnvioDRMMateriales(e.IdEnvio).Select(Mapper.DynamicMap<FrontEndDRM.Entities.MaterialDRMFrontEnd>).ToList());
                envios.ForEach(e => e.MaterialAdjuntos = _service.GetEnvioDRMMaterialesAdjuntos(e.IdEnvio).Select(Mapper.DynamicMap<FrontEndDRM.Entities.MaterialDRMFrontEnd>).ToList());
        
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return envios;
        }

        public List<FrontEndDRM.Entities.EnvioDRMFrontEnd> GetAllEnviosDRMOrderByAnio(string username)
        {
            List<FrontEndDRM.Entities.EnvioDRMFrontEnd> list            = new List<FrontEndDRM.Entities.EnvioDRMFrontEnd>();
            List<FrontEndDRM.Entities.EnvioDRMFrontEnd> enviosOrdenados = new List<FrontEndDRM.Entities.EnvioDRMFrontEnd>();
            list = GetAllEnviosDRM(username);

            foreach (FrontEndDRM.Entities.EnvioDRMFrontEnd envio in list.GroupBy(x => x.FechaCreacion.Value.Year).Select(x => x.First()).OrderByDescending(x => x.FechaCreacion.Value.Year).ToList())
            {
                enviosOrdenados.Add(new FrontEndDRM.Entities.EnvioDRMFrontEnd() { IdEnvio = envio.IdEnvio * -1, FechaCreacion = envio.FechaCreacion });
                foreach (FrontEndDRM.Entities.EnvioDRMFrontEnd enviodrm in list.Where(p => p.FechaCreacion.Value.Year == envio.FechaCreacion.Value.Year).OrderByDescending(x => x.IdEnvio).ToList())
                {
                    enviosOrdenados.Add(enviodrm);
                }
            }

            return enviosOrdenados;
        }

        public FrontEndDRM.Entities.EnvioDRMFrontEnd Get(int envioId)
        {
            FrontEndDRM.Entities.EnvioDRMFrontEnd envio = new FrontEndDRM.Entities.EnvioDRMFrontEnd();
            try
            {
                Mapper.DynamicMap(_service.GetEnvioById(envioId), envio);
                envio.Destinatarios = envio.Destinatarios.Select(Mapper.DynamicMap<FrontEndDRM.Entities.DestinatarioDRMFrontEnd>).ToList();
                envio.Destinatarios.ForEach(d => {
                                                    FrontEndDRM.Entities.UsuarioDRMFrontEnd u = new FrontEndDRM.Entities.UsuarioDRMFrontEnd();
                                                    Mapper.DynamicMap(d.Usuario, u);
                                                    d.Usuario = u;
                                                 });
                
                envio.Materiales        =  _service.GetEnvioDRMMateriales(envio.IdEnvio).Select(Mapper.DynamicMap<FrontEndDRM.Entities.MaterialDRMFrontEnd>).ToList();
                envio.MaterialAdjuntos  =  _service.GetEnvioDRMMaterialesAdjuntos(envio.IdEnvio).Select(Mapper.DynamicMap<FrontEndDRM.Entities.MaterialDRMFrontEnd>).ToList();

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return envio;
        }

        public byte[] GeneraPDFconMarcaAgua(int envioId, int materialId, string UserName, bool isAcademico, string _marcaIAE, string _marcaGenerica, string _marcaProfesor, string _marcaParticular, string _marcaMiembro, string _marcaAustral, string _marcaInstitucion, string _marcaOrganizacion)
        {
            byte[] _buffer = null;
            try
            {
                _buffer = _service.GeneraPDFconMarcaAgua(envioId, materialId, UserName, isAcademico, _marcaIAE, _marcaGenerica, _marcaProfesor, _marcaParticular, _marcaMiembro, _marcaAustral, _marcaInstitucion,  _marcaOrganizacion);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return _buffer;
        }

    }
}
