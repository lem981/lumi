using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessLogic.Enumeraciones
{
    public enum EnumEstadoPedido
    {
        Enviado_pagado = 1,
        Enviado_PendientePago = 2,
        Pendiente = 3,
        Error_PagoTarjeta = 4 ,
        Enviado_Por_Cortesia = 5,
        Envio_Manual = 6
    }
}
