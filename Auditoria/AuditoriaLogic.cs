using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using Lumini.BusinessEntities;

namespace Auditoria
{
    class AuditoriaLogic
    {
        public static DateTime _fechaEdicion = DateTime.Now;

        /// <summary>
        /// Valido que los dos objetos sean del mismo tipo
        /// </summary>
        /// <param name="object1"></param>
        /// <param name="object2"></param>
        public static void CompararTipos(object objectNuevo, object objectPersistente )
        {
            if (objectNuevo.GetType().Equals(objectPersistente.GetType()))
                return;

            Exception _newEx = new Exception("Los tipos no coinciden.\nLos objetos 1 y 2 deben ser del mismo tipo.");
            _newEx.Source = "Autoria";

            throw _newEx;                        
        }

        public static void CompararDataObject(List<object> objectNew, List<object> objectPersistente, object objectOwner, string usuario, string usuarioNT)
        {
            string _vNuevo = string.Empty;
            string _vPersistente = string.Empty;
            string _entityName = objectOwner.GetType().Name;
            string _objectType = string.Empty;
            int _idOwner = (int)GetValor(objectOwner, "Id");

            for (int i = 0; i < objectNew.Count; i++)
            {
                _objectType = objectNew[i].GetType().Name;
                string _pName = GetPropertyNameConcatenarList(objectNew[i]);
                if (_pName == null || _pName.Equals(string.Empty))
                {
                    foreach(PropertyInfo _info in objectNew[i].GetType().GetProperties())
                        _vNuevo += string.Format("{0}: {1}, ", _info.Name, GetValor(objectNew[i], _info.Name).ToString());
                }
                else
                {
                    foreach (string _str in _pName.Split(char.Parse("|")))
                        _vNuevo += string.Format("{0}: {1}, ", _str, GetValor(objectNew[i], _str).ToString());
                }
                _vNuevo += "<br>";
            }

            for (int i = 0; i < objectPersistente.Count; i++)
            {
                _objectType = objectPersistente[i].GetType().Name;
                string _pName = GetPropertyNameConcatenarList(objectPersistente[i]);
                if (_pName == null || _pName.Equals(string.Empty))
                {
                    foreach (PropertyInfo _info in objectPersistente[i].GetType().GetProperties())
                        _vPersistente += string.Format("{0}: {1}, ", _info.Name, GetValor(objectPersistente[i], _info.Name).ToString());
                }
                else
                {
                    foreach (string _str in _pName.Split(char.Parse("|")))
                        _vPersistente += string.Format("{0}: {1}, ", _str, GetValor(objectPersistente[i], _str).ToString());
                }

                _vPersistente += "<br>";
            }
            
            if (!_vPersistente.Equals(_vNuevo))        
                SaveAuditoria(_entityName,"Modificacion", _fechaEdicion, _idOwner,usuario, usuarioNT, _objectType, _vPersistente, _vNuevo);
            
        }

        /// <summary>
        /// Comparo la diferencias de datos entre los objetos
        /// </summary>
        /// <param name="objectNew"></param>
        /// <param name="objectPersistente"></param>
        /// <returns></returns>
        public static void CompararDataObject(object objectNew, object objectPersistente, string usuario, string usuarioNT)
        {               
            string _entityName = objectNew.GetType().Name;
            int _entityId = (int) objectNew.GetType().GetProperty("Id").GetValue(objectNew,null);
            string _estado = (objectPersistente.GetType().GetProperty("Id").GetValue(objectPersistente,null).ToString().Equals("0"))?"Nuevo":"Modificación";

            foreach (PropertyInfo _pinfo in objectNew.GetType().GetProperties())
            {
                if (!_pinfo.Name.ToUpper().Equals("ID") && !_pinfo.Name.ToUpper().Equals("TS"))
                { 
                    object _valorPersistente = GetValor(objectPersistente,_pinfo.Name);
                    object _valorNuevo = GetValor(objectNew, _pinfo.Name);

                    if (!_valorPersistente.Equals(_valorNuevo))
                        SaveAuditoria(_entityName, _estado, _fechaEdicion, _entityId,usuario,usuarioNT , _pinfo.Name, _valorPersistente.ToString(), _valorNuevo.ToString());                        
                }
            }              
        }

        
        static object GetValor(object T, object propertyName)
        {
            PropertyInfo _T = T.GetType().GetProperty((string)propertyName);

            if (_T == null)
                return string.Empty;

            switch(T.GetType().Name)
            {
                case "String":
                    return ((string)T);
            }



            if (_T.GetValue(T, null) == null)
                return string.Empty;

            switch (_T.GetValue(T, null).GetType().Name)
            { 
                case "DateTime":
                    if (_T.GetValue(T, null) != null)
                        return _T.GetValue(T, null).ToString();

                    break;

                case "Byte[]":
                    return "Documento";

                case "List`1":
                    return string.Empty;

                default:
                    if(_T.GetValue(T, null)!=null)
                        return _T.GetValue(T, null);

                    break;

            }

            return string.Empty;
        }

        static void SaveAuditoria(string entityName, string estado, DateTime fecha, int idDatoNegocio,string usuarioNombre, string usuarioNT, string propiedad,string valorPersistente, string valorNuevo )
        {
            string _idDatoNegocio = System.Configuration.ConfigurationSettings.AppSettings[entityName.ToUpper()].ToString();

            if (_idDatoNegocio == null || _idDatoNegocio.Equals(string.Empty))
                return;

            AuditoriaNegocio _new = new AuditoriaNegocio();

            _new.Estado = estado;
            _new.Fecha = fecha; ;
            _new.IdDatoNegocio = idDatoNegocio;
            _new.IdObjeto = int.Parse(_idDatoNegocio);
            _new.Propiedad = propiedad;
            _new.UsuarioNombre = usuarioNombre;
            _new.UsuarioNT = usuarioNT;
            _new.ValorAnterior = valorPersistente;
            _new.ValorNuevo = valorNuevo;

            (new Auditoria.DataAccess.Auditoria_DataAccess()).AuditoriaInsert(_new);
        }

        /// <summary>
        /// Retorno el nombre de la columna a concatenar
        /// </summary>
        /// <param name="T"></param>
        /// <returns></returns>
        static string GetPropertyNameConcatenarList(object T)
        {
            return System.Configuration.ConfigurationSettings.AppSettings[string.Format("{0}_CONCATENAR", T.GetType().Name.ToUpper())];
        }

    }
}
