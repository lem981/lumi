using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using FrontEnd.Tests.MaterialDigital_ws;
using System.Web.Script.Serialization;
using FrontEnd.Entities;
using FrontEnd.BusinessLogic;

namespace FrontEnd.Tests
{
    [TestClass]
    public class ServicioMaterialDigitalTest
    {
        private MaterialDigitalSoapClient materialDigitalWs = new MaterialDigitalSoapClient();

        private List<FilterWrapper> optionsProgramas;
        private List<FilterWrapper> optionsModulos;
        private List<FilterWrapper> optionsMateriales;

        [TestMethod]
        public void ServicioTest()
        {
            DateTime fechaInicio = Convert.ToDateTime("01/01/2013");
            GetFiltros(out optionsProgramas, out optionsModulos, out optionsMateriales);

            var bloques = materialDigitalWs.GetCronograma( optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id, fechaInicio, true);
            BloqueListaFrontEnd bloquesList = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);

        }

        private void GetFiltros(out List<FilterWrapper> optionsProgramas, out List<FilterWrapper> optionsModulos, out List<FilterWrapper> optionsMateriales)
        {
            var programas = materialDigitalWs.GetProgramas("Lflorido");
            optionsProgramas = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(programas);
            var modulos = materialDigitalWs.GetModulos("Lflorido", optionsProgramas[0].Id);
            optionsModulos = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(modulos);
            var materiales = materialDigitalWs.GetMaterias("Lflorido", optionsProgramas[0].Id, optionsModulos[0].Id);
            optionsMateriales = new JavaScriptSerializer().Deserialize<List<FilterWrapper>>(materiales);
        }

        [TestMethod]
        public void GetBloquesFechaInicioEnBloque()
        {
            DateTime fechaInicio = Convert.ToDateTime("01/01/2013");
            GetFiltros(out optionsProgramas, out optionsModulos, out optionsMateriales);

            var bloques = materialDigitalWs.GetCronograma(optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id, fechaInicio, true);
            BloqueListaFrontEnd bloquesList = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);
            //new CryptographyManager().GenerarLinks(bloquesList);
        }

        [TestMethod]
        public void GetBloquesFechaInicioAnteriorAlBloque()
        {
            DateTime fechaInicio = Convert.ToDateTime("01/01/2010");
            GetFiltros(out optionsProgramas, out optionsModulos, out optionsMateriales);

            var bloques = materialDigitalWs.GetCronograma(optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id, fechaInicio, true);
            BloqueListaFrontEnd bloquesList = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);

        }

        [TestMethod]
        public void GetBloquesFechaInicioPosteriorAlBloque()
        {
            DateTime fechaInicio = Convert.ToDateTime("01/01/2015");
            GetFiltros(out optionsProgramas, out optionsModulos, out optionsMateriales);

            var bloques = materialDigitalWs.GetCronograma(optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id, fechaInicio, true);
            BloqueListaFrontEnd bloquesList = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);
        }

        [TestMethod]
        public void GetListTest()
        {
            //DateTime fechaInicio = Convert.ToDateTime("01/01/2015");
            //GetFiltros(out optionsProgramas, out optionsModulos, out optionsMateriales);

            var bloques = materialDigitalWs.GetList(2434, 3529, 587);
            BloqueListaFrontEnd bloquesList = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);
        }

        [TestMethod]
        public void GetListByIdBloqueTest()
        {
            DateTime fechaInicio = Convert.ToDateTime("01/01/2015");
            GetFiltros(out optionsProgramas, out optionsModulos, out optionsMateriales);

            var bloques = materialDigitalWs.GetList(optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id);
            BloqueListaFrontEnd bloquesList = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);

            var bloquesById = materialDigitalWs.GetListByIdBloque(optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id, bloquesList.Bloques[0].IdBloque );
            BloqueListaFrontEnd bloquesListBloque = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloquesById);
        }

        [TestMethod]
        public void GetListByFechaTest()
        {
            DateTime fechaInicio = Convert.ToDateTime("01/01/2015");
            GetFiltros(out optionsProgramas, out optionsModulos, out optionsMateriales);

            var bloques = materialDigitalWs.GetList(optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id);
            BloqueListaFrontEnd bloquesList = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloques);

            foreach (BloqueFrontEnd bf in bloquesList.Bloques)
            {
                var bloquesById = materialDigitalWs.GetListByFecha(2436, 2436, -1, bf.Fecha);
                BloqueListaFrontEnd bloquesListBloque = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloquesById);
            }
            //var bloquesById = materialDigitalWs.GetListByFecha(optionsProgramas[0].Id, optionsModulos[0].Id, optionsMateriales[0].Id, bloquesList.Bloques[0].Fecha );
            //BloqueListaFrontEnd bloquesListBloque = new JavaScriptSerializer().Deserialize<BloqueListaFrontEnd>(bloquesById);
        }


    }
}
