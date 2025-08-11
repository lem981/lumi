using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.EnviosDRM;
using Lumini.BusinessEntities.Envios;
using System.Data;
using System.DirectoryServices;
using System.Configuration;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class AprobadorDRMManager
    {
        private AprobadorDRMDataAccess _aprobadorDRMDataAccess = new AprobadorDRMDataAccess();
        string LADP_PAHT { get { return ConfigurationSettings.AppSettings["LDAP_PATH"]; } }
        string LADP_USER { get { return ConfigurationSettings.AppSettings["LADP_USER"]; } }
        string LADP_PASS { get { return ConfigurationSettings.AppSettings["LADP_PASS"]; } }

        /// <summary>
        /// Retorno la entidad de conexión a active directory
        /// </summary>
        DirectoryEntry LADP_ROOT { get { return (new DirectoryEntry(LADP_PAHT, LADP_USER, LADP_PASS)); } }
        public IList<Aprobador> GetAprobadores()
        {
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            string query = System.Configuration.ConfigurationSettings.AppSettings["QUERY_APROBADORES_DRM"].ToString();
            search.Filter = query;
            search.PropertiesToLoad.Add("memberOf");
            search.PropertiesToLoad.Add("sn");
            search.PropertiesToLoad.Add("givenName");
            search.PropertiesToLoad.Add("mail");

            SearchResultCollection mySearchResultColl = search.FindAll();
            IList<Aprobador> aprobadores = new List<Aprobador>();
            foreach (SearchResult result in mySearchResultColl)
            {
                foreach (string prop in result.Properties["memberOf"])
                {
                    if (prop.Contains(System.Configuration.ConfigurationSettings.AppSettings["GRUPO_APROBADORES_DRM"]))
                    {
                        var aprobador = new Aprobador();
                        
                        if (result.Properties["mail"].Count > 0)
                        {
                            aprobador.Nombre = result.Properties["SN"].Count > 0 ? result.Properties["SN"][0].ToString() : string.Empty;
                            aprobador.Apellido = result.Properties["givenName"].Count > 0 ? result.Properties["givenName"][0].ToString() : string.Empty;
                            aprobador.EMail = result.Properties["mail"][0].ToString();
                            aprobadores.Add(aprobador);
                        }
                    }
                }
            }

            return aprobadores;
        }

        public IList<string> GetDestinatariosDeRechazo()
        {
            DirectorySearcher search = new DirectorySearcher(LADP_ROOT);
            string query = System.Configuration.ConfigurationSettings.AppSettings["QUERY_LUMINI_CPGD"].ToString();
            search.Filter = query;
            search.PropertiesToLoad.Add("memberOf");
            search.PropertiesToLoad.Add("sn");
            search.PropertiesToLoad.Add("givenName");
            search.PropertiesToLoad.Add("mail");

            SearchResultCollection mySearchResultColl = search.FindAll();
            IList<string> destinatariosDeRechazo = new List<string>();
            foreach (SearchResult result in mySearchResultColl)
            {
                foreach (string prop in result.Properties["memberOf"])
                {
                    if (prop.Contains(System.Configuration.ConfigurationSettings.AppSettings["GRUPO_LUMINI_CPGD"]))
                    {
                        if (result.Properties["mail"].Count > 0)
                            destinatariosDeRechazo.Add(result.Properties["mail"][0].ToString());
                    }
                }
            }

            return destinatariosDeRechazo;
        }

        /// <summary>
        /// Retorna un objeto <see cref="Aprobador"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="Aprobador" /></param>
        /// <returns>Un objeto <see cref="Aprobador"/>.</returns>
        public Aprobador Get(int id)
        {
            return this._aprobadorDRMDataAccess.Get(id);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as Aprobador.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Aprobador> GetList()
        {
            return this._aprobadorDRMDataAccess.GetList();
        }

        /// <summary>
        /// Inserta un objeto <see cref="Aprobador"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="aprobador">El objeto <see cref="Aprobador"/> a insertar.</param>
        public void Insert(Aprobador aprobador)
        {
            this._aprobadorDRMDataAccess.Insert(aprobador);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Aprobador"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="aprobador">El objeto <see cref="Aprobador"/> a actualizar.</param>
        public void Update(Aprobador aprobador)
        {
            int rowsAffected = this._aprobadorDRMDataAccess.Update(aprobador);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Elimina un objeto <see cref="AprobadorPedido"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="AprobadorPedido" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._aprobadorDRMDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

    }
}
