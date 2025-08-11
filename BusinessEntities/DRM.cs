using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    public class DRM
    {
        Guid _idDrm;
        int? _idUsuarioCPGD;
        int? _idUsuarioPublishing;
        int _idMaterialAcademico = 0;
        int? _idPedidoDetallePublishing;
        int _cantidadCopiasPermitidas;
        int _cantidadAperturasPermitidas;
        int _cantidadCopiasRealizadas;
        int _cantidadAperturasRealizadas;
        DateTime _fechaLiminite;
        DateTime? _fechaEnvioMail;
        DateTime? _fechaUltimoAcceso;
        string _ipUltimoAcceso;
        string _estado;
        string _usuarioLogin;
        string _usuarioPassword;
        bool _permiritGrabar;
        string _titulo;
        string _drmPassword;
        int? _idDrmManual = 0;


        /// <summary>
        /// Retorna o asigna el atributo idDRM
        /// </summary>
        public Guid idDRM
        {
            get { return _idDrm; }
            set { _idDrm = value; }
        }

        /// <summary>
        /// Retona o asigna el atributo idUsuarioSCPD
        /// </summary>
        public int? idUsuarioCGPD
        {
            get { return _idUsuarioCPGD; }
            set { _idUsuarioCPGD = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo idUsuarioPublishing
        /// </summary>
        public int? idUsuarioPublishing
        {
            get { return _idUsuarioPublishing; }
            set { _idUsuarioPublishing = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo idMaterialAcademico
        /// </summary>
        public int idMaterialAcademico
        {
            get { return _idMaterialAcademico; }
            set { _idMaterialAcademico = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo idPedidoDetallePublishing
        /// </summary>
        public int? idPedidoDetallePublishing
        {
            get { return _idPedidoDetallePublishing; }
            set { _idPedidoDetallePublishing = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo cantidadCopiasPeritidas
        /// </summary>
        public int CantidadCopiasPermitidas
        {
            get { return _cantidadCopiasPermitidas; }
            set { _cantidadCopiasPermitidas = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo CantidadAperturasPermitidas
        /// </summary>
        public int CantidadAperturasPermitidas
        {
            get { return _cantidadAperturasPermitidas; }
            set { _cantidadAperturasPermitidas = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo CantidadCopiasRealizadas
        /// </summary>
        public int CantidadCopiasRealizadas
        {
            get { return _cantidadCopiasRealizadas; }
            set { _cantidadCopiasRealizadas = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo CantidadAperturasRealizadas
        /// </summary>
        public int CantidadAperturasRealizadas
        {
            get { return _cantidadAperturasRealizadas; }
            set { _cantidadAperturasRealizadas = value; }
        }

        /// <summary>
        /// Retona o asigna el atributo FechaLimite
        /// </summary>
        public DateTime FechaLimite
        {
            get { return _fechaLiminite; }
            set { _fechaLiminite = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo FechaEnvioMail
        /// </summary>
        public DateTime? FechaEnvioMail
        {
            get { return _fechaEnvioMail; }
            set { _fechaEnvioMail = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributi FechaUltimoAcceso
        /// </summary>
        public DateTime? FechaUltimoAcceso
        {
            get { return _fechaUltimoAcceso; }
            set { _fechaUltimoAcceso = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo IPUltimoAcceso
        /// </summary>
        public string IP_ultimoAcceso
        {
            get { return _ipUltimoAcceso; }
            set { _ipUltimoAcceso = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo estado
        /// </summary>
        public string Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo usuarioLogin
        /// </summary>
        public string UsuarioLogin
        {
            get { return _usuarioLogin; }
            set { _usuarioLogin = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo UsuarioPassword
        /// </summary>
        public string UsuarioPassword
        {
            get { return _usuarioPassword; }
            set { _usuarioPassword = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo PermitirGrabar
        /// </summary>
        public bool PermitirGrabar
        {
            get { return _permiritGrabar; }
            set { _permiritGrabar = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Titulo
        /// </summary>
        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo DrmPassword
        /// </summary>
        public string DrmPassword
        {
            get { return _drmPassword; }
            set { _drmPassword = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo idDrmManual
        /// </summary>
        public int? IdDrmManual
        {
            get { return _idDrmManual; }
            set { _idDrmManual = value; }
        }
    }

}
                                    