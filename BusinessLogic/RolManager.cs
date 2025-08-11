using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Logica de negocio para la entidad Rol
    /// </summary>
    public class RolManager : BusinessLogicComponent
    {
        private RolDataAccess _accesoDatos = new RolDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="Rol"/>, segun su primary key.
        /// </summary>
        /// <param name="iD">El atributo Id del objeto <see cref="Rol" /></param>
        /// <returns>Un objeto <see cref="Rol"/>.</returns>
        public Rol Get(int iD)
        {
            return this._accesoDatos.Get(iD); ;
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Rol.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<Rol> List()
        {
            return this._accesoDatos.List();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as Rol.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Rol> GetList()
        {
            return this._accesoDatos.GetList();
        }

        /// <summary>
        /// Returno Rol by nombre like
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public List<Rol> GetListByNombre(string text)
        {
            return (new DataAccess.RolDataAccess()).GetListByNombre(text);
        }

        public DataTable GetDataSource(string nombre)
        {
            return (new DataAccess.RolDataAccess()).GetDataSource(nombre);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as Rol.
        /// insertando en la coleccion el objeto pasado por parametro
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Rol> GetList(string value, string text)
        {
            return this._accesoDatos.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as Rol.
        /// insertando en la coleccion el objeto que represeanta el item todos seleccionados
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Rol> GetListWithAllItem()
        {
            return this._accesoDatos.GetList("-1", "<Todos>");
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as Rol.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Rol> GetList(string valueMember, string displayMember, string value, string text)
        {
            _accesoDatos.displayMember = displayMember;
            _accesoDatos.valueMember = valueMember;
            return this._accesoDatos.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as Rol.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            return this._accesoDatos.GetDataSet();
        }

        /// <summary>
        /// Asigan las funciones seleccianadas al rol
        /// </summary>
        /// <param name="rol"></param>
        /// <param name="funcionesSeleccionadas"></param>
        /// <param name="funcionesDeseleccionadas"></param>
        public void AsignarRolFuncion(Rol rol, List<Funcion> funcionesSeleccionadas, List<Funcion> funcionesDeseleccionadas)
        {

            //Si no existe el rol lo creo
            if (rol.Id.Equals(0))
                (new BusinessLogic.RolManager()).Insert(rol);
            else
                (new BusinessLogic.RolManager()).Update(rol);

            //Obtengo las funciones asignadas al rol
            List<RolFuncion> _lrf = (new BusinessLogic.RolFuncionManager()).GetListByRolId(rol.Id);

            //desasigno las funciones no seleccionadas
            var _nsel = from RF in _lrf
                        join F in funcionesDeseleccionadas on RF.FuncionId equals F.Id    
                        where RF.RolId == rol.Id
                        select RF;

            foreach (RolFuncion Rf in _nsel)
                (new BusinessLogic.RolFuncionManager()).Delete(Rf.Id);

            //Asigno las nuevas funciones
            foreach (Funcion F in funcionesSeleccionadas)
            {
                var _exist = from RF in _lrf
                             where RF.FuncionId == F.Id
                             select RF;

                if (_exist.Count() == 0)
                {
                    RolFuncion _new = new RolFuncion();
                    _new.RolId = rol.Id;
                    _new.FuncionId = F.Id;
                    (new BusinessLogic.RolFuncionManager()).Insert(_new);
                }
            }
        }

        /// <summary>
        /// Inserta un objeto <see cref="Rol"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="rol">El objeto <see cref="Rol"/> a insertar.</param>
        public void Insert(Rol rol)
        {
            this._accesoDatos.Insert(rol);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="Rol"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="rol">El objeto <see cref="Rol"/> a actualizar.</param>
        public void Update(Rol rol)
        {
            int rowsAffected = this._accesoDatos.Update(rol);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Elimina un objeto <see cref="Rol"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="iD">El atributo Id del objeto <see cref="Rol" /></param>
        public void Delete(int iD)
        {
            int rowsAffected = this._accesoDatos.Delete(iD);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }
    }
}