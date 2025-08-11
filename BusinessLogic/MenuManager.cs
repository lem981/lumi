using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
    /// <summary>
    /// Acciones Sobre controles
    /// </summary>
    public class MenuManager
    {        
        /// <summary>
        /// Retorno solo las funciones de Menú y el usuario según los roles
        /// </summary>
        /// <returns></returns>
        public static IList<Funcion> GetFuncionTopMenu(string userName, string excluir)
        {
            var _menu = from m in (new FuncionManager()).GetList()
                        join rf in (new RolFuncionManager()).GetList() on m.Id equals rf.FuncionId
                        join r in (new RolManager()).GetList() on rf.RolId equals r.Id
                        join u in (new Security.SecurityManager()).GetGroupByUser(userName) on r.Nombre.TrimEnd() equals u.TrimEnd()
                        orderby m.Orden ascending                         
                        where m.EsMenu && m.NivelMenu ==1  && m.Referencia != excluir
                        select m;

            IList<Funcion> _result = new List<Funcion>();

            foreach (Funcion _entity in _menu)
            {
                var _val = from x in _result
                          where x.Id == _entity.Id
                          select x;

                if (_val.Count() == 0)
                    _result.Add(_entity);
            }

            return _result;
        }

        /// <summary>
        /// Retorno los items menú para el padre y el usuario según los roles
        /// </summary>
        /// <param name="idPadre"></param>
        /// <returns></returns>
        public static IList<Funcion> GetFuncionItemMenu(int idPadre,string userName, string excluir)
        {
            var _menu = from m in (new FuncionManager()).GetList()
                        join rf in (new RolFuncionManager()).GetList() on m.Id equals rf.FuncionId
                        join r in (new RolManager()).GetList() on rf.RolId equals r.Id
                        join u in (new Security.SecurityManager()).GetGroupByUser(userName) on r.Nombre.TrimEnd() equals u.TrimEnd()
                        orderby m.Orden ascending
                        where m.EsMenu && m.PadreId == idPadre && m.Referencia != excluir
                        select m;

            IList<Funcion> _result = new List<Funcion>();

            foreach (Funcion _entity in _menu)
            {
                var _val = from x in _result
                           where x.Id == _entity.Id
                           select x;

                if (_val.Count() == 0)
                    _result.Add(_entity);
            }

            return _result;
        }        
    }
}
