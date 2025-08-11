using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.DataAccess.EnviosDRM;
using Lumini.BusinessEntities.Envios;
using System.Data;
using Lumini.BusinessEntities.EnviosDRM;
using Lumini.BusinessLogic.Envios;

namespace Lumini.BusinessLogic.EnviosDRM
{
    public class MaterialAdjuntoDRMManager
    {
        private MaterialAdjuntoDRMDataAccess _materialAdjuntoDRMDataAccess = new MaterialAdjuntoDRMDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="MaterialAdjunto"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialAdjunto" /></param>
        /// <returns>Un objeto <see cref="MaterialAdjunto"/>.</returns>
        public MaterialDRM Get(MaterialDRM materialAdjunto)
        {
            return _materialAdjuntoDRMDataAccess.Get(materialAdjunto.IdMaterial);
        }

        /// <summary>
        /// Retorna un objeto <see cref="MaterialAdjunto"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialAdjunto" /></param>
        /// <returns>Un objeto <see cref="MaterialAdjunto"/>.</returns>
        public MaterialDRM Get(int IdMaterial)
        {
            return _materialAdjuntoDRMDataAccess.Get(IdMaterial);
        }


        public List<MaterialDRM> GetList(EnvioDRM envio)
        {
            return _materialAdjuntoDRMDataAccess.GetList(envio.IdEnvio);
        }

        /// <summary>
        /// Actualiza un objeto <see cref="MaterialAdjunto"/> en la base de datos.
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="materialAdjunto">El objeto <see cref="MaterialAdjunto"/> a actualizar.</param>
        public void InsertOrUpdate(MaterialDRM materialAdjunto)
        {
            if (materialAdjunto.IdMaterial != -1)
            {
                if (materialAdjunto.Modified)
                {
                    materialAdjunto.Peso = ((byte[])materialAdjunto.Documento).Length;
                    this._materialAdjuntoDRMDataAccess.Update(materialAdjunto);
                }
            }
            else
            {
                materialAdjunto.Peso = ((byte[])materialAdjunto.Documento).Length;
                int id = this._materialAdjuntoDRMDataAccess.Insert(materialAdjunto);
                new ReflectionManager().setId(materialAdjunto, "IdMaterial", id);
            }
            materialAdjunto.SetUnModified();
        }

        public void Delete(int id)
        {
            int rowsAffected = this._materialAdjuntoDRMDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }



        /// <summary>
        /// Dada una lista de materiales, filtra los que estan marcados como "EnEliminacion", eliminandolos.
        /// </summary>
        /// <param name="destinatarios">Lista de materiales a filtrar.</param>
        /// <returns>Lista de materiales filtrada.</returns>
        public List<MaterialDRM> FiltrarMaterialesEliminados(IList<MaterialDRM> materiales)
        {
            var matFiltrados = new List<MaterialDRM>();
            foreach (var mat in materiales)
            {
                if (mat.EnEliminacion && mat.IdMaterial != -1)
                    Delete(mat.IdMaterial);

                if (!mat.EnEliminacion)
                    matFiltrados.Add(mat);
            }

            return matFiltrados;
        }

    }
}
