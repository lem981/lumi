using System;
using System.Configuration;
using System.Collections.Specialized;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessLogic;
using Lumini.BusinessEntities;
using Lumini.BusinessLogic.Enumeraciones;
using Lumini.BusinessLogic.EnviosDRM;


namespace DecidirManager
{
    public class Manager
    {
        NameValueCollection _params = new NameValueCollection();
        string Moneda { get { return (_params[parameterValue(DecidirParameter.Moneda)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.Moneda)].ToString(); } }
        string ValidacionDomicilio { get { return (_params[parameterValue(DecidirParameter.ValidacionDomicilio)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.ValidacionDomicilio)].ToString(); } }
        DateTime FechaHora = DateTime.Now;// { get { return DateTime.Parse((_params[parameterValue(DecidirParameter.FechaHora)] == null) ? DateTime.Now.ToString() : _params[parameterValue(DecidirParameter.FechaHora)].ToString()); } }
        string CodAutorizacion { get { return (_params[parameterValue(DecidirParameter.CodAutorizacion)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.CodAutorizacion)].ToString(); } }
        int Cuotas { get { return int.Parse((_params[parameterValue(DecidirParameter.Cuotas)] == null) ? "0" : _params[parameterValue(DecidirParameter.Cuotas)].ToString()); } }
        string ValidarFechaNac { get { return (_params[parameterValue(DecidirParameter.ValidaFechaNac)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.ValidaFechaNac)].ToString(); } }
        string ValidarNroDoc { get { return (_params[parameterValue(DecidirParameter.ValidaNroDoc)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.ValidaNroDoc)].ToString(); } }
        string Titular { get { return (_params[parameterValue(DecidirParameter.Titular)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.Titular)].ToString(); } }
        decimal Monto { get { return decimal.Parse((_params[parameterValue(DecidirParameter.Monto)] == null) ? "0" : _params[parameterValue(DecidirParameter.Monto)].ToString()); } }
        string MailComprador { get { return (_params[parameterValue(DecidirParameter.EmailComprador)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.EmailComprador)].ToString(); } }
        string ValidaNroPuerta { get { return (_params[parameterValue(DecidirParameter.ValidaNroPuerta)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.ValidaNroPuerta)].ToString(); } }
        string ValidaTipoDoc { get { return (_params[parameterValue(DecidirParameter.ValidaTipoDoc)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.ValidaTipoDoc)].ToString(); } }
        int NroOperacion { get { return int.Parse((_params[parameterValue(DecidirParameter.NroOperacion)] == null) ? "0" : _params[parameterValue(DecidirParameter.NroOperacion)].ToString()); } }
        string Resultado { get { return (_params[parameterValue(DecidirParameter.Resultado)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.Resultado)].ToString(); } }
        string Tarjeta { get { return (_params[parameterValue(DecidirParameter.Tarjeta)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.Tarjeta)].ToString(); } }
        string UrlPost { get { return (_params[parameterValue(DecidirParameter.PostUrl)] == null)? string.Empty: _params[parameterValue(DecidirParameter.PostUrl)]; }}
        string Institucion { get { return (_params[parameterValue(DecidirParameter.Institucion)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.Institucion)].ToString(); } }
        string ParaUso { get { return (_params[parameterValue(DecidirParameter.ParaUso)] == null) ? string.Empty : _params[parameterValue(DecidirParameter.ParaUso)].ToString(); } }

        public Manager(NameValueCollection param )
        {
            _params = param;

            if (NroOperacion == 0)
            {
                Log_Perameters();
                return;
            }

            Log_Perameters();
            PersistirDedidirResultado();
            PersistirDRM();
        }

        /// <summary>
        /// Registra el log de los parametros requeridos
        /// </summary>
        void Log_Perameters()
        {
            //Dejo el catch vacio xq no requeriro logear errores en este metodo 
            // ni elevar una excepción
            try
            {
                DecidirManager.Log.LogWrite(LogParameterValue());
            }
            catch { }
            finally { }
        }

        /// <summary>
        /// Crea y persiste el objeto Decidir Resultado
        /// </summary>
        void PersistirDedidirResultado()
        {
            DecidirResultado _entity = new DecidirResultado();
            _entity.CodAutorizacion = CodAutorizacion;
            _entity.Cuotas = Cuotas;
            _entity.FechaHora = FechaHora;
            _entity.MailComprador = MailComprador;
            _entity.Moneda = Moneda;
            _entity.Monto = Monto;
            _entity.NroOperacion = NroOperacion;
            _entity.Resultado = Resultado;
            _entity.Tarjeta = Tarjeta;
            _entity.Titular = Titular;
            _entity.ValidacionDomicilio = ValidacionDomicilio;
            _entity.ValidaFechaNac = ValidarFechaNac;
            _entity.ValidaNroDoc = ValidarNroDoc;
            _entity.ValidaNroPuerta = ValidaNroPuerta;
            _entity.ValidaTipoDoc = ValidaTipoDoc;

            (new DecidirResultadoManager()).Insert(_entity);
        }

        /// <summary>
        /// Persisto el objeto DRM
        /// </summary>
        void PersistirDRM()
        {
            if (Resultado.ToUpper().Contains("RE"))
            {
                (new PedidoIAEPublishingManager()).CambiarEstado(NroOperacion, EnumEstadoPedido.Error_PagoTarjeta);
                return;
            }

            PedidoIAEPublishing _pedido     = (new PedidoIAEPublishingManager()).Get(NroOperacion);
            UsuarioIAEPublishing _Usuario   = (new UsuarioIAEPublishingManager()).Get(_pedido.IdUsuarioIAEP);
            (new EnvioDRMManager()).GenerarDesdeDecidir(NroOperacion, ParaUso, Institucion);
            if (UrlPost.Equals(string.Empty))
            {
                if (_pedido.MontoTotalUSD == 0 || (_Usuario.IsProfesor && _Usuario.ExcentoDoNotCopy))
                    (new PedidoIAEPublishingManager()).CambiarEstado(NroOperacion, EnumEstadoPedido.Enviado_Por_Cortesia);
                else
                    (new PedidoIAEPublishingManager()).CambiarEstado(NroOperacion, EnumEstadoPedido.Enviado_PendientePago);
            }
            else
            {
                if (_pedido.MontoTotalUSD == 0 || (_Usuario.IsProfesor && _Usuario.ExcentoDoNotCopy))
                    (new PedidoIAEPublishingManager()).CambiarEstado(NroOperacion, EnumEstadoPedido.Enviado_Por_Cortesia);
                else
                    (new PedidoIAEPublishingManager()).CambiarEstado(NroOperacion, EnumEstadoPedido.Enviado_PendientePago);                 
            }

        }


        /// <summary>
        /// Retorna el formato para el log
        /// </summary>
        /// <returns></returns>
        string LogParameterValue()
        {
            return string.Format("Log Date: {0}\n" +
                    "[Moneda:{1}][ValidacionDomicilio:{2}][FechaHora:{3}]\n" +
                    "[CodAutorización:{4}][Cuotas:{5}][ValidarFechaNac:{6}]\n" +
                    "[ValidarNroDoc:{7}][Titular:{8}][Monto:{9}]\n" +
                    "[MailComprador:{10}][ValidarNroPerta:{11}][ValidarTipoDoc:{12}]\n" +
                    "[NroOperación:{13}][Resultado:{14}][Tarjeta:{15}]",
                    DateTime.Now.ToString(), Moneda, ValidacionDomicilio, _params[parameterValue(DecidirParameter.FechaHora)].ToString(),
                    CodAutorizacion, Cuotas.ToString(), ValidarFechaNac,
                    ValidarNroDoc, Titular, Monto.ToString(),
                    MailComprador, ValidaNroPuerta, ValidaTipoDoc,
                    NroOperacion.ToString(), Resultado, Tarjeta);

        }

        /// <summary>
        /// Retorna el nombre del parametro desde el archivo de configuración
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        string parameterValue(DecidirParameter param)
        {
            return ConfigurationSettings.AppSettings[param.ToString()];
        }

        /// <summary>
        /// Enumero los parametros 
        /// </summary>
        enum DecidirParameter
        {
            Moneda,
            ValidacionDomicilio,
            FechaHora,
            CodAutorizacion,
            Cuotas,
            ValidaFechaNac,
            ValidaNroDoc,
            Titular,
            Monto,
            EmailComprador,
            ValidaNroPuerta,
            ValidaTipoDoc,
            NroOperacion,
            Resultado,
            Tarjeta,
            PostUrl,
            Institucion,
            ParaUso
        }
    }
}
