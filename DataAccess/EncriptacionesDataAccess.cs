using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Practices.EnterpriseLibrary.Data;
using Microsoft.Practices.EnterpriseLibrary.Common;

using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;


namespace Lumini.DataAccess
{
    public class EncriptacionesDataAccess
    {

        private EntityAdapter<Encriptaciones> _adapter = new EntityAdapter<Encriptaciones>();
        private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("Id", "Id");
            mappings.Add("IdMaterial", "IdMaterial");
            mappings.Add("FechaAlta", "FechaAlta");
            mappings.Add("FechaOPN", "FechaOPN");
            mappings.Add("FechaPDF", "FechaPDF");
            mappings.Add("OpnGenerado", "OpnGenerado");
            mappings.Add("PdfGenerado", "PdfGenerado");
            return mappings;
        }

        /// <summary>
        /// Rertona el objeto Encriptaciones correspondiente al id
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        public Encriptaciones Get(int id)
        {
            Encriptaciones entity;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Encriptaciones_Get_SP", id))
            {
                entity = this._adapter.ExecuteOne(reader, _mappings);
            }
            return entity;
        }


        /// <summary>
        /// Retorna la lista de Encriptaciones
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetList()
        {
            List<Encriptaciones> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Encriptaciones_Sel_SP"))
            {
                objects = (List<Encriptaciones>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }


        /// <summary>
        /// Persiste la Encriptacion en la db
        /// </summary>
        /// <param name="nObjec"></param>
        public void Insert(Encriptaciones nObjec)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Encriptaciones_Ins_SP", nObjec.IdMaterial, nObjec.FechaAlta, nObjec.FechaOPN, nObjec.FechaPDF, nObjec.OpnGenerado, nObjec.PdfGenerado);
        }
                                    

        /// <summary>
        /// Actualiza el estado de la generación OPN en la tabla Encriptaciones
        /// </summary>
        /// <param name="idDRM"></param>
        public void ActualizarEstadoOPN(Encriptaciones nObjec)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Encriptaciones_Upd_Estado_Opn_Sp", nObjec.Id, nObjec.OpnGenerado);
        }

        /// <summary>
        /// Actualiza el estado de la generación OPN en la tabla Encriptaciones
        /// </summary>
        /// <param name="idDRM"></param>
        public void ActualizarEstadoPDF(Encriptaciones nObjec)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("Encriptaciones_Upd_Estado_PDF_Sp", nObjec.Id, nObjec.PdfGenerado);
        }

        /// <summary>
        /// Retorna la lista con las Encriptaciones que requieren actualizar 
        /// los archivos OPN
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetOPNpendientes()
        {
            List<Encriptaciones> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Encriptaciones_GET_OPN_Pendientes_Sp"))
            {
                objects = (List<Encriptaciones>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna la lista con las Encriptaciones que requieren actualizar 
        /// los archivos PDF
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetPDFpendientes()
        {
            List<Encriptaciones> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Encriptaciones_GET_PDF_Pendientes_Sp"))
            {
                objects = (List<Encriptaciones>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Retorna la lista con las Encriptaciones que requieren actualizar 
        /// los archivos PDF
        /// </summary>
        /// <returns></returns>
        public List<Encriptaciones> GetAllpendientes()
        {
            List<Encriptaciones> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("Encriptaciones_GET_All_Pendientes_Sp"))
            {
                objects = (List<Encriptaciones>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        
    }
}
