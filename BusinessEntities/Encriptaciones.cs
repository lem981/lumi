using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    /// <summary>
    /// Notificaciones Entity
    /// </summary>
    public class Encriptaciones
    {
        int _id;
        int _idMaterial;
        DateTime _fechaAlta;
        DateTime? _fechaOPN;
        DateTime? _fechaPDF;
        int _opnGenerado;
        int _pdfGenerado;

        /// <summary>
        /// Retorna o asigna el atributo id
        /// </summary>
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo IdMaterial
        /// </summary>
        public int IdMaterial
        {
            get { return _idMaterial; }
            set { _idMaterial = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo FehcaAlta
        /// </summary>
        public DateTime FechaAlta
        {
            get { return _fechaAlta; }
            set { _fechaAlta = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo FechaOPN
        /// </summary>
        public DateTime? FechaOPN
        {
            get { return _fechaOPN; }
            set { _fechaOPN = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo FechaPDF
        /// </summary>
        public DateTime? FechaPDF
        {
            get { return _fechaPDF; }
            set { _fechaPDF = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo OpnGenerado
        /// </summary>
        public int OpnGenerado
        {
            get { return _opnGenerado; }
            set { _opnGenerado = value; }
        }

        /// <summary>
        /// Retorna o asigna el atributo PdfGenerado
        /// </summary>
        public int PdfGenerado
        {
            get { return _pdfGenerado; }
            set { _pdfGenerado = value; }
        }
    }
}
