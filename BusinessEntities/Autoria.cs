using System;

namespace Lumini.BusinessEntities
{
    /// <summary>
    /// Entidad de negocio Autoria
    /// </summary>
    [Serializable]
    public class Autoria: MaterialAcademicoMencion
    {

        int _id;
        string _nombre;
        string _segundoNombre;
        string _apellido;
        string _mencion;
        string _cuil;
        string _tipoDocumento;
        string _documento;
        string _procedencia;
        bool _isDelete = false;
        int? _idDear;
        string _descripcionEspanol;
        string _descripcionPortugues;
        string _descripcionIngles;


        /// <summary>
        /// Retorna o asigna el  id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorna o asigna el nombre
        /// </summary>
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        /// <summary>
        /// Retorno o asigna el Segundo Nombre
        /// </summary>
        public string SegundoNombre
        {
            get { return _segundoNombre; }
            set { _segundoNombre = value; }
        }

        /// <summary>
        /// Retorno o asigna el apellido
        /// </summary>
        public string Apellido
        {
            get { return _apellido; }
            set { _apellido = value; }
        }

        /// <summary>
        /// Retorna o asigna la mencion
        /// </summary>
        public string Mencion
        {
            get { return _mencion; }
            set { _mencion = value; }
        }

        /// <summary>
        /// retorna o asigna el cuil
        /// </summary>
        public string Cuil
        {
            get { return _cuil; }
            set { _cuil = value; }
        }

        /// <summary>
        /// Retorno o asigna el TipoDocumento
        /// </summary>
        public string TipoDocumento
        {
            get { return _tipoDocumento; }
            set { _tipoDocumento = value; }
        }

        /// <summary>
        /// Retorno o asigna el Documento
        /// </summary>
        public string Documento
        {
            get { return _documento; }
            set { _documento = value; }
        }

        /// <summary>
        /// Retorna o asigna la procedencia
        /// </summary>
        public string Procedencia
        {
            get { return _procedencia; }
            set { _procedencia = value; }
        }

        /// <summary>
        /// Retorna o asigan isDelete
        /// </summary>
        public bool IsDelete
        {
            get { return _isDelete; }
            set { _isDelete = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo _idDear
        /// </summary>
        public int? Id_Dear
        {
            get { return _idDear; }
            set { _idDear = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo DescripcionEspanol
        /// </summary>
        public string DescripcionEspanol
        {
            get { return _descripcionEspanol; }
            set { _descripcionEspanol = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo DescripcionPortugues
        /// </summary>
        public string DescripcionPortugues
        {
            get { return _descripcionPortugues; }
            set { _descripcionPortugues = value; }
        }

        /// <summary>
        /// Retorna o Asigna el atributo DescripcionIngles
        /// </summary>
        public string DescripcionIngles
        {
            get { return _descripcionIngles; }
            set { _descripcionIngles = value; }
        }
    }
}
