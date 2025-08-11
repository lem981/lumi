using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.Envios;
using Lumini.BusinessEntities.Envios;
using System.Data;


namespace Lumini.BusinessLogic.Envios
{
    public class LogManager
    {

        private LogDataAccess _logDataAccess = new LogDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="Log"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Log" /></param>
        /// <returns>Un objeto <see cref="Log"/>.</returns>
        public LogEnvio Get(int id)
        {
            return this._logDataAccess.Get(id);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as Log.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<LogEnvio> GetList()
        {
            return this._logDataAccess.GetList();
        }



        /// <summary>
        /// Inserta un objeto <see cref="Log"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="log">El objeto <see cref="Log"/> a insertar.</param>
        public void Insert(LogEnvio log)
        {
            this._logDataAccess.Insert(log);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Log"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="log">El objeto <see cref="Log"/> a actualizar.</param>
        public void Update(LogEnvio log)
        {
            int rowsAffected = this._logDataAccess.Update(log);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Elimina un objeto <see cref="LogPedido"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="LogPedido" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._logDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        public void Insert(LogError log)
        {
            this._logDataAccess.Insert(log);
        }

        public void InsertLogDownload(List<LogDescargas> listaDescargas)
        {
            string xmlDescargas = "<?xml version=\"1.0\" encoding=\"utf-16\"?><ArrayOfDescargas>";
            foreach (LogDescargas log in listaDescargas)
            {
                xmlDescargas += "<Descarga>" + 
                                "<IdEnvio>" + log.IdEnvio + "</IdEnvio>" +
                                "<IdPrograma>" + log.idPrograma + "</IdPrograma>" +
                                "<IdModulo>" + log.IdModulo + "</IdModulo>" +
                                "<FechaBloque>" + ((log.FechaBloque.HasValue) ? log.FechaBloque.Value.ToString("yyyy-MM-dd HH:mm:ss.fff") : "1900-01-01") + "</FechaBloque>" +
                                "<FechaGrilla>" + ((log.FechaGrilla.HasValue) ? log.FechaGrilla.Value.ToString("yyyy-MM-dd HH:mm:ss.fff") : "1900-01-01") + "</FechaGrilla>" +
                                "<IdBloque>" + ((log.IdBloque.HasValue) ? log.IdBloque.Value.ToString() : "-1") + "</IdBloque>" +
                                "<IdMaterial>" + ((log.IdMaterial.HasValue) ? log.IdMaterial.Value.ToString() : "-1") + "</IdMaterial>" +
                                "<FechaDescarga>" + log.FechaDescarga.ToString("yyyy-MM-dd HH:mm:ss.fff") + "</FechaDescarga>" +
                                "<Usuario>" + log.Usuario + "</Usuario>" +
                                "<VersionCarpeta>" + log.VersionCarpeta + "</VersionCarpeta>" + 
                                "</Descarga>";
            }
            xmlDescargas += "</ArrayOfDescargas>";

            this._logDataAccess.InsertLogDownload(xmlDescargas);
        }
    }
}
