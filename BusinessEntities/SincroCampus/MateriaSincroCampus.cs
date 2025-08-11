using System.Runtime.Serialization;

namespace Lumini.BusinessEntities.SincroCampus
{
    [DataContract]
    public class MateriaSincroCampus
    {
        [DataMember]
        public int Id { get; set; }
        [DataMember]
        public string Materia { get; set; }
        [DataMember]
        public string Area { get; set; }
    }
}
