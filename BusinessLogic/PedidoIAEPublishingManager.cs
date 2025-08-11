using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Logica de negocio para la entidad PedidoIAEPublishing
    /// </summary>
    public class PedidoIAEPublishingManager : BusinessLogicComponent
    {
        private PedidoIAEPublishingDataAccess _pedidoIAEPublishingDataAccess = new PedidoIAEPublishingDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="PedidoIAEPublishing"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="PedidoIAEPublishing" /></param>
        /// <returns>Un objeto <see cref="PedidoIAEPublishing"/>.</returns>
        public PedidoIAEPublishing Get(int id)
        {
            PedidoIAEPublishing _entity = (new PedidoIAEPublishingDataAccess()).Get(id);
            _entity.PedidoDetalle = (new PedidoIAEPDetalleManager()).GetByPedido(_entity.Id);
            return _entity;
        }

        /// <summary>
        /// Retorna el pedido para el id el usuario
        /// </summary>
        /// <param name="id"></param>
        /// <param name="idUsuarioPublisging"></param>
        /// <returns></returns>
        public PedidoIAEPublishing Get(int id, int idUsuarioPublisging)
        {
            PedidoIAEPublishing _entity = (new PedidoIAEPublishingDataAccess()).Get(id, idUsuarioPublisging);
            _entity.PedidoDetalle = (new PedidoIAEPDetalleManager()).GetByPedido(_entity.Id);
            return _entity;
        }

        /// <summary>
        /// Retorna el nuevo pedido para el usuarioIAE
        /// Si el usuario tiene pedidos pendientes retorna el ultimo pedido
        /// si no crea un nuevo pedido
        /// </summary>
        /// <param name="idUsuarioIAEP"></param>
        /// <returns></returns>
        public PedidoIAEPublishing GetNewPedidoSharePoint(object idUsuarioIAEP)
        {
            int _idEstadoPendiente = (int)Enumeraciones.EnumEstadoPedido.Pendiente;
            PedidoIAEPublishing _entity = new PedidoIAEPublishing();

            if ((int)idUsuarioIAEP > 0)
            {
                _entity = (new PedidoIAEPublishingDataAccess()).GetNewPedidoSharePoint((int)idUsuarioIAEP, _idEstadoPendiente);
                _entity.PedidoDetalle = (new PedidoIAEPDetalleManager()).GetByPedido(_entity.Id);
            }
            else
            {
                _entity.IdUsuarioIAEP = (int)idUsuarioIAEP;
                _entity.IdEstadoPedido = _idEstadoPendiente;
                _entity.MontoTotalUSD = 0;
                _entity.MontoTotalPesos = 0;
                _entity.PedidoDetalle = new List<PedidoIAEPDetalle>();
            }

            if (_entity.PedidoDetalle.Count == 0)
            {
                _entity.MontoTotalUSD = 0;
                _entity.MontoTotalPesos = 0;
            }

            return _entity;
        }

        /// <summary>
        /// Agrega el detalle al pedido si el usuario es anonimo
        /// </summary>
        /// <param name="pedidoIAEP"></param>
        /// <param name="pedidoDetalle"></param>
        /// <returns></returns>
        public void AddDetalleUsuarioAnonimo(PedidoIAEPublishing pedidoIAEP, int idMaterialAcademico, int cantidadImpresiones, decimal precioUSD, decimal precioPesos)
        {
            var _result = from PD in pedidoIAEP.PedidoDetalle
                          where PD.IdMaterialAcademico == idMaterialAcademico
                          select PD;

            if (_result.Count() > 0)
            {
                _result.ElementAt(0).CantidadImpresiones = cantidadImpresiones;
            }
            else
            {
                PedidoIAEPDetalle _pDetalle = new PedidoIAEPDetalle();
                _pDetalle.IdMaterialAcademico = idMaterialAcademico;
                _pDetalle.CantidadImpresiones = cantidadImpresiones;
                _pDetalle.FechaVencimiento = DateTime.Now;
                _pDetalle.PrecioUnitarioUSD = precioUSD;
                _pDetalle.PrecioUnitarioPesos = precioPesos;
                pedidoIAEP.MontoTotalUSD += (precioUSD * cantidadImpresiones);
                pedidoIAEP.MontoTotalPesos += (precioPesos * cantidadImpresiones);
                pedidoIAEP.PedidoDetalle.Add(_pDetalle);
            }
            //calculo el total del pedido
            pedidoIAEP.MontoTotalPesos = 0;
            pedidoIAEP.MontoTotalUSD = 0;
            foreach (PedidoIAEPDetalle pd in pedidoIAEP.PedidoDetalle)
            {
                pedidoIAEP.MontoTotalPesos += (pd.PrecioUnitarioPesos * decimal.Parse(pd.CantidadImpresiones.ToString()));
                pedidoIAEP.MontoTotalUSD += (pd.PrecioUnitarioUSD * decimal.Parse(pd.CantidadImpresiones.ToString()));
            }
        }


        /// <summary>
        /// Persiste el pedido del usuario anonimo
        /// </summary>
        /// <param name="pedidoIAE"></param>
        /// <param name="idUsuarioPublishing"></param>
        /// <returns></returns>
        public PedidoIAEPublishing PersistirPedidoAnonimo(PedidoIAEPublishing pedidoIAE, object idUsuarioPublishing)
        {
            PedidoIAEPublishing _pedido = GetNewPedidoSharePoint(idUsuarioPublishing);
            foreach (PedidoIAEPDetalle _detalle in pedidoIAE.PedidoDetalle)
            {
                _detalle.IdPedidoIAEPublishing = _pedido.Id;
                (new PedidoIAEPDetalleManager()).Insert(_detalle);
            }

            return Get(_pedido.Id);
        }

        /// <summary>
        /// Retorno los Pedidos relacionados al usuario
        /// </summary>
        /// <param name="idUsuarioPublishing"></param>
        /// <returns></returns>
        public List<PedidoIAEPublishing> GetPedidosByUsuarioIAEPublishing(object idUsuarioPublishing)
        {
            return (new PedidoIAEPublishingDataAccess()).GetByUsuarioIAEPublishing((int)idUsuarioPublishing);
        }

        /// <summary>
        /// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as PedidoIAEPublishing.
        /// </summary>
        /// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
        public ICollection<PedidoIAEPublishing> List()
        {
            return this._pedidoIAEPublishingDataAccess.List();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPublishing.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPublishing> GetList()
        {
            return this._pedidoIAEPublishingDataAccess.GetList();
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPublishing.
        /// insertando en la coleccion el objeto pasado por parametro
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPublishing> GetList(string value, string text)
        {
            return this._pedidoIAEPublishingDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPublishing.
        /// insertando en la coleccion el objeto que represeanta el item todos seleccionados
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPublishing> GetListWithAllItem()
        {
            return this._pedidoIAEPublishingDataAccess.GetList("-1", "<Todos>");
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as PedidoIAEPublishing.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<PedidoIAEPublishing> GetList(string valueMember, string displayMember, string value, string text)
        {
            _pedidoIAEPublishingDataAccess.displayMember = displayMember;
            _pedidoIAEPublishingDataAccess.valueMember = valueMember;
            return this._pedidoIAEPublishingDataAccess.GetList(value, text);
        }

        /// <summary>
        /// Genera el pedido para el profesor y con material tipo teaching Note
        /// </summary>
        /// <param name="idUsuarioIAE"></param>
        /// <param name="idMaterialAcademico"></param>
        public void GenerarPedidoTeachingNote(int idUsuarioIAE, int idMaterialAcademico)
        {
            UsuarioIAEPublishing _user = (new UsuarioIAEPublishingManager()).Get(idUsuarioIAE);
            if (!_user.IsProfesor)
            {
                Exception ex = new Exception("El usuario seleccionado no es profesor");
                ex.Source = "Lumini";
                throw ex;
            }

            try
            {
                PedidoIAEPublishing _pedido = new PedidoIAEPublishing();
                _pedido.IdUsuarioIAEP = idUsuarioIAE;
                _pedido.IdEstadoPedido = (int)Enumeraciones.EnumEstadoPedido.Pendiente;
                _pedido.MontoTotalPesos = 0;
                _pedido.MontoTotalUSD = 0;
                _pedido.Fecha = DateTime.Now;
                _pedido.IdTipoPago = 3;
                _pedido.PedidoDetalle = new List<PedidoIAEPDetalle>();

                Insert(_pedido);
                AddPedidoDetalle(_pedido, idMaterialAcademico, 1, 0, 0);

                (new DrmManager()).GenerarDesdeDecidir(_pedido.Id);
                _pedido.IdEstadoPedido = (int)Enumeraciones.EnumEstadoPedido.Enviado_Por_Cortesia;
                Update(_pedido);
            }
            catch (Exception _ex)
            {
                throw _ex;
            }
        }

        /// <summary>
        /// Retorna un objeto <see cref="DataSet"/>, con todos los/as PedidoIAEPublishing.
        /// </summary>
        /// <returns>Un objeto <see cref="DataSet"/>.</returns>
        public DataSet GetDataSet()
        {
            return this._pedidoIAEPublishingDataAccess.GetDataSet();
        }

        /// <summary>
        /// Inserta un objeto <see cref="PedidoIAEPublishing"/> en la base de datos.
        /// <seealso cref="Update"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="pedidoIAEPublishing">El objeto <see cref="PedidoIAEPublishing"/> a insertar.</param>
        public void Insert(PedidoIAEPublishing pedidoIAEPublishing)
        {
            this._pedidoIAEPublishingDataAccess.Insert(pedidoIAEPublishing);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="PedidoIAEPublishing"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="pedidoIAEPublishing">El objeto <see cref="PedidoIAEPublishing"/> a actualizar.</param>
        public void Update(PedidoIAEPublishing pedidoIAEPublishing)
        {
            int rowsAffected = this._pedidoIAEPublishingDataAccess.Update(pedidoIAEPublishing);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Agrega un detalle al pedido
        /// </summary>
        public void AddPedidoDetalle(PedidoIAEPublishing pedidoIAE, int idMaterialAcademico, int cantidadImpresiones, decimal precioUSD, decimal precioPesos)
        {
            PedidoIAEPDetalle _pd = new PedidoIAEPDetalle();

            _pd.IdPedidoIAEPublishing = pedidoIAE.Id;
            _pd.IdMaterialAcademico = idMaterialAcademico;
            _pd.CantidadImpresiones = cantidadImpresiones;
            _pd.PrecioUnitarioUSD = precioUSD;
            _pd.PrecioUnitarioPesos = precioPesos;
            _pd.FechaVencimiento = DateTime.Now;
            (new PedidoIAEPDetalleManager()).Insert(_pd);
            pedidoIAE.PedidoDetalle.Add(_pd);
        }

        /// <summary>
        /// Elimina un objeto <see cref="PedidoIAEPublishing"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="PedidoIAEPublishing" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._pedidoIAEPublishingDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

        /// <summary>
        /// Cancela el pedido
        /// </summary>
        /// <param name="idPedido"></param>
        public void CancelarPedido(object idPedido)
        {
            (new PedidoIAEPublishingDataAccess()).CancelarPedido((int)idPedido);
        }

        /// <summary>
        /// Cambia el estado del pedido y genera el historico    
        /// </summary>
        /// <param name="idPedido"></param>
        /// <param name="estadoPedido"></param>
        public void CambiarEstado(int idPedido, Enumeraciones.EnumEstadoPedido estadoPedido)
        {
            if (estadoPedido.Equals(Enumeraciones.EnumEstadoPedido.Pendiente))
                throw new Exception("No se puede pasar un pedido a estado pendiete");

            (new PedidoIAEPublishingDataAccess()).CambioEstado(idPedido, (int)estadoPedido);
        }

        /// <summary>
        /// Retorna el dataset para cargar la tabla principal del formulario pedido
        /// </summary>
        /// <param name="fechaDesde"></param>
        /// <param name="fechaHasta"></param>
        /// <param name="idEstado"></param>
        /// <param name="idFacturado"></param>
        /// <param name="idUsuarioPublishing"></param>
        /// <returns></returns>
        public DataSet GetDataSource(DateTime fechaDesde, DateTime fechaHasta, int idEstado, bool idFacturado, int idUsuarioPublishing, int idTipoUsuario)
        {
            return (new PedidoIAEPublishingDataAccess()).GetPedidoDataSource(fechaDesde, fechaHasta, idEstado, idFacturado, idUsuarioPublishing, idTipoUsuario);
        }

        /// <summary>
        /// Devuelve el listado de materiales que están relacionados con el pedido
        /// </summary>
        /// <returns></returns>
        public object GetMateriales(int idPedido)
        {

            // Grilla de materiales
            var resultado = from D in (new PedidoIAEPDetalleManager()).GetByPedido(idPedido)
                            join M in (new MaterialAcademicoManager()).GetList() on D.IdMaterialAcademico equals M.Id
                            join TM in (new TipoMaterialManager()).GetList() on M.IdTipoMaterial equals TM.Id
                            select new
                            {
                                Codigo = M.Codigo,
                                Tipo = TM.Descripcion,
                                Titulo = M.Titulo,
                                Impresiones = D.CantidadImpresiones,
                                PrecioUSD = D.PrecioUnitarioUSD.ToString("##,##0.00"),
                                PrecioPesos = D.PrecioUnitarioPesos.ToString("##,##0.00"),
                                SubtotalUSD = (D.PrecioUnitarioUSD * D.CantidadImpresiones).ToString("##,##0.00"),
                                SubtotalPesos = (D.PrecioUnitarioPesos * D.CantidadImpresiones).ToString("##,##0.00"),
                            };

            return resultado.ToArray();
        }
    }
}