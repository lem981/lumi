using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities.Envios
{
    
    public class Profesor : EnvioEntity
    {
        public int IdProfesor { get; private set; }
        public int IdActividad { get; private set; }
        public int IdBloque { get; private set; }
        public int IdEnvio { get; private set; }
        public bool EsNuevo { get; set; }
        public DateTime FechaAlta{get;set;}
        public bool EnEliminacion { get; set; }
        private string _documento;
        public string Documento 
        { 
            get
            {
                return _documento;
            }
            set
            {
                if (value != _documento)
                {
                    _documento = value;
                    this.SetModified();
                }
            }
        }

        private string _dedicacion;
        public string Dedicacion
        {
            get
            {
                return _dedicacion;
            }
            set
            {
                if (value != _dedicacion)
                {
                    _dedicacion = value;
                    this.SetModified();
                }
            }
        }
        
        public string TipoDocumento { get; set; }
        
        private string _adNickName;
        public string ADNickName 
        { 
            get
            {
                return _adNickName;
            } 
            set
            {
                if(value!=_adNickName)
                {
                    _adNickName=value;
                    this.SetModified();
                }
            } 
        }

        private string _titulo;
        public string Titulo
        {
            get
            {
                return _titulo;
            }
            set
            {
                if (value != _titulo)
                {
                    _titulo = value;
                    this.SetModified();
                }
            }
        }

        
        private string _nombre;
        public string Nombre
        {
            get
            {
                return _nombre;
            }
            set
            {
                if (value != _nombre)
                {
                    _nombre = value;
                    this.SetModified();
                }
            }
        }

        private string _apellido;
        public string Apellido
        {
            get
            {
                return _apellido;
            }
            set
            {
                if (value != _apellido)
                {
                    _apellido = value;
                    this.SetModified();
                }
            }
        }

        private int _idSiplac;
        public int IdSiplac
        {
            get
            {
                return _idSiplac;
            }
            set
            {
                if (value != _idSiplac)
                {
                    _idSiplac = value;
                    this.SetModified();
                }
            }
        }

        

        public Profesor()
        {
            // si id == -1 entonces el registro es nuevo
            IdProfesor = -1;
        }

    }
}
