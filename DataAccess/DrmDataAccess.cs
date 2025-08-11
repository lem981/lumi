using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;
using QServices.ComponentLibrary.Collections.Adapters;
using Lumini.BusinessEntities;

namespace Lumini.DataAccess
{
    public class DrmDataAccess :DataAccessComponent
	{
		private EntityAdapter<DRM> _adapter = new EntityAdapter<DRM>();
		private static PropertyMappingCollection _mappings = InitMappings();

        /// <summary>
        /// Inicializa los mappings entre los campos de la base de datos
        /// y las propiedades del objeto.
        /// </summary>
        /// <returns>Un objeto <see cref="PropertyMappingCollection"/>.</returns>
        private static PropertyMappingCollection InitMappings()
        {
            PropertyMappingCollection mappings = new PropertyMappingCollection();
            mappings.Add("idDRM", "idDRM");
            mappings.Add("idUsuarioCGPD", "idUsuarioCPGD");
            mappings.Add("idUsuarioPublishing", "idUsuarioPublishing");
            mappings.Add("idMaterialAcademico", "idMaterialAcademico");
            mappings.Add("idPedidoDetallePublishing", "idPedidoDetalle");
            mappings.Add("FechaLimite", "FechaLiminite");
            mappings.Add("FechaEnvioMail", "FechaEnvioMail");
            mappings.Add("FechaUltimoAcceso", "FechaUltimoAccesso");
            mappings.Add("IP_ultimoAcceso", "IpUltimoAcceso");
            mappings.Add("Estado", "Estado");
            mappings.Add("PermitirGrabar", "PermiteGrabar");
            mappings.Add("CantidadCopiasPermitidas", "CantidadCopiasPermitidas");
            mappings.Add("CantidadAperturasPermitidas", "CantidadAperturasPermitidas");
            mappings.Add("CantidadCopiasRealizadas", "CantidadCopiasRealizadas");
            mappings.Add("CantidadAperturasRealizadas", "CantidadAperturasRealizadas");
            mappings.Add("UsuarioLogin", "Usuario_login"); 
            mappings.Add("UsuarioPassword", "Usuario_Password");
            mappings.Add("Titulo", "Titulo");
            mappings.Add("DrmPassword", "DrmPassword");
            mappings.Add("IdDrmManual", "IdDRMManual");

            return mappings;
        }

        /// <summary>
        /// Rertona el object drm correspondiente al id solicitado
        /// </summary>
        /// <param name="idDRM"></param>
        /// <returns></returns>
        public DRM Get(Guid idDRM)
        {
            DRM entity;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("DRM_validar_Get_sp", idDRM))
            {
                entity = this._adapter.ExecuteOne(reader, _mappings);
            }           
            return entity;
        }     

        public List<DRM> GetList()
        {
            List<DRM> objects;
            Database db = DatabaseFactory.CreateDatabase();
            using (IDataReader reader = db.ExecuteReader("DRM_validacio_Sel_Sp"))
            {
                objects = (List<DRM>)this._adapter.Execute(reader, _mappings);
            }
            return objects;
        }

        /// <summary>
        /// Persiste el objecto DRM
        /// </summary>
        /// <param name="objec"></param>
        public void Insert(DRM objec)
        {
            Database db = DatabaseFactory.CreateDatabase();
            DataTable _dt = db.ExecuteDataSet("DRM_validacion_Ins_Sp", objec.idUsuarioCGPD, objec.idUsuarioPublishing, objec.idMaterialAcademico,
                objec.idPedidoDetallePublishing, objec.FechaLimite, objec.FechaEnvioMail, objec.FechaUltimoAcceso, objec.IP_ultimoAcceso,
                objec.Estado, objec.PermitirGrabar, objec.CantidadCopiasPermitidas, objec.CantidadAperturasPermitidas, objec.CantidadCopiasRealizadas,
                objec.CantidadAperturasRealizadas, objec.DrmPassword,objec.IdDrmManual).Tables[0];

            foreach (DataRow r in _dt.Rows)
                objec.idDRM = new Guid(r[0].ToString());            
        }

        /// <summary>
        /// Actualiza los datos del DRM
        /// </summary>
        /// <param name="objec"></param>
        public void Update(DRM objec)
        {
            Database db = DatabaseFactory.CreateDatabase();
            db.ExecuteNonQuery("DRM_validacion_Upd_sp", objec.idDRM, objec.FechaUltimoAcceso,
                objec.IP_ultimoAcceso, objec.Estado, objec.CantidadCopiasRealizadas, objec.CantidadAperturasRealizadas);
        }
    }
}
