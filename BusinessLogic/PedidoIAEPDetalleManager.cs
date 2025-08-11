using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Logica de negocio para la entidad PedidoIAEPDetalle
    /// </summary>
    public class PedidoIAEPDetalleManager : BusinessLogicComponent
    {
        private PedidoIAEPDetalleDataAccess _pedidoIAEPDetalleDataAccess = new PedidoIAEPDetalleDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="PedidoIAEPDetalle"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="PedidoIAEPDetalle" /></param>
        /// <returns>Un objeto <see cref="PedidoIAEPDetalle"/>.</returns>
        public PedidoIAEPDetalle Get(int id)
        {
            return this._pedidoIAEPDetalleDataAccess.Get(id); ;
        }

        /// <summary>
        /// Retorna el detalle del pedido
        /// </summary>
        /// <param name="idPedidoIAEP"></param>
        /// <returns></returns>
        public List<PedidoIAEPDetalle> GetByPedido(object idPedidoIAEP)
        {
            return (new PedidoIAEPDetalleDataAccess()).GetByPedido((int)idPedidoIAEP);
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PedidoIAEPDetalle.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<PedidoIAEPDetalle> List()
        {
            return this._pedidoIAEPDetalleDataAccess.List();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPDetalle.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPDetalle> GetList()
        {
            return this._pedidoIAEPDetalleDataAccess.GetList();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPDetalle.
        /// insertando en la coleccion el objeto pasado por parametro
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPDetalle> GetList(string value, string text)
        {
            return this._pedidoIAEPDetalleDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPDetalle.
        /// insertando en la coleccion el objeto que represeanta el item todos seleccionados
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPDetalle> GetListWithAllItem()
        {
            return this._pedidoIAEPDetalleDataAccess.GetList("-1", "<Todos>");
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPDetalle.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPDetalle> GetList(string valueMember, string displayMember, string value, string text)
        {
            _pedidoIAEPDetalleDataAccess.displayMember = displayMember;
            _pedidoIAEPDetalleDataAccess.valueMember = valueMember;
            return this._pedidoIAEPDetalleDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as PedidoIAEPDetalle.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            return this._pedidoIAEPDetalleDataAccess.GetDataSet();
        }

        /// <summary>
        /// Inserta un objeto <see cref="PedidoIAEPDetalle"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="pedidoIAEPDetalle">El objeto <see cref="PedidoIAEPDetalle"/> a insertar.</param>
        public void Insert(PedidoIAEPDetalle pedidoIAEPDetalle)
        {
            PedidoIAEPublishing _pedido = (new PedidoIAEPublishingManager()).Get(pedidoIAEPDetalle.IdPedidoIAEPublishing);
            UsuarioIAEPublishing _usuarioIAE = (new UsuarioIAEPublishingManager()).Get(_pedido.IdUsuarioIAEP);
            TipoUsuario tpu = (new TipoUsuarioManager()).Get(_usuarioIAE.IdTipoUsuario);

            if (_usuarioIAE.IsProfesor || tpu.Descripcion.ToLower() == "miembro")
                pedidoIAEPDetalle.CantidadImpresiones = 1;

            this._pedidoIAEPDetalleDataAccess.Insert(pedidoIAEPDetalle);
        }        

        /// <summary>
        /// Actualiza un objeto <see cref="PedidoIAEPDetalle"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="pedidoIAEPDetalle">El objeto <see cref="PedidoIAEPDetalle"/> a actualizar.</param>
        public void Update(PedidoIAEPDetalle pedidoIAEPDetalle)
        {
            int rowsAffected = this._pedidoIAEPDetalleDataAccess.Update(pedidoIAEPDetalle);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Elimina un objeto <see cref="PedidoIAEPDetalle"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="PedidoIAEPDetalle" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._pedidoIAEPDetalleDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        } 

        /// <summary>
        /// Cancela el pedido
        /// </summary>
        /// <param name="idPedidoIAEP"></param>
        public void CancelarPedido(int idPedidoIAEP)
        {
            (new PedidoIAEPublishingDataAccess()).CancelarPedido(idPedidoIAEP);
        }
    }
}