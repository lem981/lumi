using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    public class DecidirResultado
    {
        int _id;
        string _moneda;
        string _validacionDomicilio;
        DateTime? _fechaHora;
        string _codAutorización;
        int _cuotas;
        string _validaFechaNac;
        string _validaNroDoc;
        string _titular;
        decimal _monto;
        string _mailComprador;
        string _validaNroPuerta;
        string _validaTipoDoc;
        int _nroOperacion;
        string _resultado;
        string _tarjeta;

        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set {_id =value;}
        }

        /// <summary>
        /// Retorna o asgina el atributo Moneda
        /// </summary>
        public string Moneda
        {
            get { return _moneda; }
            set { _moneda = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ValidacionDomicilio
        /// </summary>
        public string ValidacionDomicilio
        {
            get { return _validacionDomicilio; }
            set { _validacionDomicilio = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo FechaHora
        /// </summary>
        public DateTime? FechaHora
        {
            get { return _fechaHora; }
            set { _fechaHora = value;}
        }

        /// <summary>
        /// Retorna o asigna el atributo CodAutorizacion
        /// </summary>
        public string CodAutorizacion
        {
            get { return _codAutorización; }
            set { _codAutorización = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Cuotas
        /// </summary>
        public int Cuotas
        {
            get { return _cuotas; }
            set { _cuotas = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ValidaFechaNac
        /// </summary>
        public string ValidaFechaNac
        {
            get { return _validaFechaNac; }
            set { _validaFechaNac = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ValidaNroDoc
        /// </summary>
        public string ValidaNroDoc
        {
            get { return _validaNroDoc; }
            set { _validaNroDoc = value; }
        }

        /// <summary>
        /// Retorna o asigan el atributo Titular
        /// </summary>
        public string Titular
        {
            get { return _titular; }
            set { _titular = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Monto
        /// </summary>
        public decimal Monto
        {
            get { return _monto; }
            set { _monto = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo MailComprador
        /// </summary>
        public string MailComprador
        {
            get { return _mailComprador; }
            set { _mailComprador = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ValidaNroPuerta
        /// </summary>
        public string ValidaNroPuerta
        {
            get { return _validaNroPuerta; }
            set { _validaNroPuerta = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo ValidaTipoDoc
        /// </summary>
        public string ValidaTipoDoc
        {
            get { return _validaTipoDoc; }
            set { _validaTipoDoc = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo NroOperacion
        /// </summary>
        public int NroOperacion
        {
            get { return _nroOperacion; }
            set { _nroOperacion = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Resultado
        /// </summary>
        public string Resultado
        {
            get { return _resultado; }
            set { _resultado = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo Tarjeta
        /// </summary>
        public string Tarjeta
        {
            get { return _tarjeta; }
            set { _tarjeta = value; }
        }                    
    }
}
               