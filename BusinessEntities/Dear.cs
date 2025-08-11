using System;

namespace Lumini.BusinessEntities
{
    [Serializable]
    public class Dear : BusinessEntityComponent
    {
        int _id;
        string _descripcionEspanol;
        string _descripcionIngles;
        private string _descripcionPortugues;

        /// <summary>
        /// Retorna o Asigna el atributo Id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorno o Asigna el atributo _descripcionEspanol
        /// </summary>
        public string DescripcionEspanol
        {
            get { return _descripcionEspanol; }
            set { _descripcionEspanol = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo _descripcionIngles
        /// </summary>
        public string DescripcionIngles
        {
            get { return _descripcionIngles; }
            set { _descripcionIngles = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo _descripcionIngles
        /// </summary>
        public string DescripcionPortugues
        {
            get { return _descripcionPortugues; }
            set { _descripcionPortugues = value; }
        }
    }
}
