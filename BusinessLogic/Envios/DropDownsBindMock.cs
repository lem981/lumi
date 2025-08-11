using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
namespace Lumini.BusinessLogic.Envios
{
    public class DropDownsBindMock
    {
        public List<LineaProgramaWrapper> GetLineaProgramas(){
            var lineaList = new List<LineaProgramaWrapper>();
            for (int i = 1; i <= 5; i++) {
                var linea = new LineaProgramaWrapper() { Id = i, Nombre = "LineaPrograma" + i };
                lineaList.Add(linea);
            }
            return lineaList;
        }

        public List<ProgramaWrapper> GetProgramas(int linea)
        {
            var programaList = new List<ProgramaWrapper>();
            for (int i = 1; i <= 5; i++)
            {
                var programa = new ProgramaWrapper() { Id = i, Nombre = "ProgramaDeLinea "+ linea +"-Numero: "+ i };
                if (i % 2 == 0)
                    programa.Electivo = true;
                else
                    programa.Electivo = false;
                programa.DataValue = programa.Id.ToString() + "|" + programa.Electivo.ToString();
                programaList.Add(programa);           
            }

            return programaList;
        }

        public List<EdicionWrapper> GetEdiciones(int programa)
        {
            var edicionList = new List<EdicionWrapper>();
            for (int i = 1; i <= 5; i++)
            {
                var edicion = new EdicionWrapper() { Id = i, Nombre = "EdicionDePrograma" + programa + "-Numero: " + i };
                edicionList.Add(edicion);
            }
            return edicionList;
        }

        public List<ModuloWrapper> GetModulos(int programa, int edicion)
        {
            var moduloList = new List<ModuloWrapper>();
            for (int i =1; i <= 5; i++)
            {
                ModuloWrapper modulo;
                if (i % 2 == 0)
                {
                    //FIM FEM VÁLIDAS
                    modulo = new ModuloWrapper() { Id = i, Nombre = "Módulo-Programa: " + programa + " -Edicion: " + i, FechaFIM = Convert.ToDateTime("12/08/2013"), FechaFEM = Convert.ToDateTime("31/12/2013") };

                }
                else { 
                    //FIM FEM INVÁLIDAS
                    modulo = new ModuloWrapper() { Id = i, Nombre = "Módulo-Programa: " + programa + " -Edicion: " + i, FechaFIM = Convert.ToDateTime("17/08/2013"), FechaFEM = Convert.ToDateTime("15/08/2013") };

                }
                modulo.DataValue = modulo.Id.ToString() + "|" + modulo.FechaFIM.ToShortDateString() + "|" + modulo.FechaFEM.ToShortDateString();
                moduloList.Add(modulo);
            }
            return moduloList;
        }

        public List<MateriaWrapper> GetMaterias(int modulo)
        {
            var materiaList = new List<MateriaWrapper>();
            for (int i = 1; i <= 5; i++)
            {
                var materia = new MateriaWrapper() { Id = i, Nombre = "Materia de Modulo: " + modulo + " -Numero: " + i };
                materiaList.Add(materia);
            }
            return materiaList;
        }

        //public List<Bloque> GetBloques(int lineaProgramaId, int programaId, int edicionId, int modulo, DateTime moduloFIM, DateTime moduloFEM, int? materia) {
        //    var bloqueList = new List<Bloque>();
        //    for(int i=1;i<=5;i++){
        //       var unBloque = new Bloque { Fecha = DateTime.Now.Date, Turno = DateTime.Now.Date };
        //       if (modulo == 1)
        //       {
        //           unBloque.Terminado = true;
        //       }
        //       else {
        //           unBloque.Terminado = false;
        //       }
        //       bloqueList.Add(unBloque);
        //   }
        //    return bloqueList;
            
        //}
        

        public object GetTipoProgramas(int tipoPrograma)
        {
            var tipoProgramaList = new List<TipoProgramaWrapper>();
            for (int i = 1; i <= 5; i++)
            {
                var linea = new TipoProgramaWrapper() { Id = i, Nombre = "TipoDePrograma" + i };
                tipoProgramaList.Add(linea);
            }
            return tipoProgramaList;
        }
    }
}
