using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.SiplacWs;

namespace Lumini.DataAccess.Envios
{
    public class SiplacDataAccess
    {
        private SiplacWebServiceClient siplacWs = new SiplacWs.SiplacWebServiceClient();

        public lineaProgramaDTO[] GetLineaProgramas()
        {
            return siplacWs.findLineasActivas();
        }

        public tipoProgramaDTO[] GetTipoPrograma(int linea) {
            return siplacWs.findTipoDeProgramaByLinea(linea);
        }

        public programaDTO[] GetProgramas(int linea,int tipoPrograma, int edicion)
        {
            return siplacWs.findProgramaBy(linea,tipoPrograma,edicion);
        }

        public int[] GetEdiciones(int lineaPrograma,int tipoPrograma)
        {
           return  siplacWs.findEdicionByLineaAndTipoPrograma(lineaPrograma,tipoPrograma); 
        }

        public moduloDTO[] GetModulos(int IdPrograma)
        {
            return siplacWs.findModulosByPrograma(IdPrograma);
        }

        public materiaDTO[] GetMaterias(int modulo)
        {
            return siplacWs.findMateriaByModulo(modulo);
        }

        public List<TipoProgramaWrapper> GetTipoProgramasMock(int tipoPrograma)
        {
            var tipoProgramaList = new List<TipoProgramaWrapper>();
            for (int i = 1; i <= 5; i++)
            {
                var linea = new TipoProgramaWrapper() { Id = i, Nombre = "TipoDePrograma" + i };
                tipoProgramaList.Add(linea);
            }
            return tipoProgramaList;
           

        }

        //public object getGestionDecambioMaterial(int modulo, int material)
        //{
        //    var material = siplacWs.findGestionesDeCambioDeMaterial(modulo, material);
        
        //}

        public bloqueExtWithSecuenciaDTO[] getBloquesByModuloAndMateria(int moduloId, int materiaId)
        {
            return siplacWs.findBloquesByModuloAndMateria(moduloId, materiaId);
        }


        public gestionCambioMaterialDTO[] GetGestionesDeCambioDeMaterial(int moduloId, int? materiaId)
        {
            return  siplacWs.findGestionesDeCambioDeMaterial(moduloId, (int) materiaId);
        }

        public gestionCambioMaterialDTO GetUltimaGestionDeCambioDeMaterial(int moduloId, int? materiaId)
        {
            var GestionesDeCambioDeMaterialDTO = GetGestionesDeCambioDeMaterial(moduloId, (int)materiaId);
            if (GestionesDeCambioDeMaterialDTO == null)
                return null;
            return GestionesDeCambioDeMaterialDTO[GestionesDeCambioDeMaterialDTO.Count() - 1];
        }

        public gestionCambioBloqueDTO[] GetGestionesDeCambioDeBloque(int moduloId, int? materiaId)
        {
            return siplacWs.findGestionesDeCambioDeBloque(moduloId, (int) materiaId);
        }

        public gestionCambioProfesorDTO[] GetGestionesDeCambioDeProfesor(int moduloId, int? materiaId)
        {
            return siplacWs.findGestionesDeCambioDeProfesor(moduloId, (int)materiaId);
        }

    }

}
