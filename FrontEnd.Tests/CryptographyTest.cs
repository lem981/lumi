using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FrontEnd.BusinessLogic;

namespace FrontEnd.Tests
{
    /// <summary>
    /// Descripción resumida de CryptographyTest
    /// </summary>
    [TestClass]
    public class CryptographyTest
    {
        public CryptographyTest()
        {

        }

        [TestMethod]
        public void EncriptarTest()
        {
            string mensajeAEncriptar = "Descripcion Mensaje123";
            string mensajeEncriptado = new CryptographyManager().EscribirToken(mensajeAEncriptar);
            string mensajeDesencriptado = new CryptographyManager().LeerToken(mensajeEncriptado);

            Assert.AreEqual(mensajeAEncriptar, mensajeDesencriptado);
        }

        [TestMethod]
        public void EncriptarDescargaTest()
        {
            // IdMaterial + IdDestinatario + fechaDescarga 
            DateTime fechaInicial = DateTime.Now;
            string mensajeAEncriptar = "23432|" + "3242|" + fechaInicial ;
            string mensajeEncriptado = new CryptographyManager().EscribirToken(mensajeAEncriptar);
            string mensajeDesencriptado = new CryptographyManager().LeerToken(mensajeEncriptado);

            DateTime fechaDescarga = Convert.ToDateTime( mensajeDesencriptado.Split('|')[2]);

            TimeSpan dif = fechaDescarga.Subtract(fechaInicial);

           Assert.IsTrue(dif.Minutes < 30);
        }
    }
}
