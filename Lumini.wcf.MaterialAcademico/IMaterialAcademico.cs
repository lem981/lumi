using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Lumini.wcf.MaterialAcademico
{

    // NOTE: If you change the interface name "IService1" here, you must also update the reference to "IService1" in Web.config.

    [ServiceContract]
    public interface IMaterialAcademico
    {

        [OperationContract]
        MaterialAcademicoEntity GetById(int idMaterialAcademicoLumini);

        // TODO: Add your service operations here
    }


    // Use a data contract as illustrated in the sample below to add composite types to service operations.
    [DataContract]
    public class MaterialAcademicoEntity
    {
        [DataMember]
        public string UNID
        { get;set;}

        [DataMember]
        public string Codigo
        { get; set; }

        [DataMember]
        public string Titulo
        { get; set; }

        [DataMember]
        public string Tipo
        { get; set; }

        [DataMember]
        public string Origen
        { get; set; }

        [DataMember]
        public string Estado
        { get; set; }

        [DataMember]
        public string Activo
        { get; set; }

        [DataMember]
        public string ISBN
        { get; set; }

        [DataMember]
        public string Fecha_Publicacion
        { get; set; }

        [DataMember]
        public List<AreasAcademicaEntity> Areas_Academicas
        { get; set; }

        [DataMember]
        public string Idioma
        { get; set; }

        [DataMember]
        public List<AutorEntity> Autores
        { get; set; }

        [DataMember]
        public int NroPagina
        { get; set; }

        [DataMember]
        public DateTime Fecha_Actualizacion
        { get; set; }

        [DataMember]
        public string Codigo_Origen
        { get; set; }

        [DataMember]
        public string Region
        { get; set; }

        [DataMember]
        public DateTime Fecha_Ultima_Modif
        { get; set; }
                
        [DataMember]
        public string MaterialProvisorio
            {get;set;}
        [DataMember]
        public string Fecha_Vto
        { get; set; }
    }

    [DataContract]
    public class AutorEntity
    {
        [DataMember]
        public int Id
        { get; set; }

        [DataMember]
        public string PrimerNombre
        { get; set; }

        [DataMember]
        public string SegundoNombre
        { get; set; }

        [DataMember]
        public string Apellido
        { get; set; }
    }

    [DataContract]
    public class AreasAcademicaEntity
    {
        [DataMember]
        public int Id
        { get; set; }

        [DataMember]
        public string Descripcion
        { get; set; }
    }
}
