using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lumini.BusinessEntities
{
    public class MaterialRelacionado
    {
        int _idMaterialAcademicoPrincipal;
        int _idMAterialAcademicoRelacion;
        string _nombreTipoMaterial;
        string _codigo;
        string _titulo;

        public int IdMaterialAcademicoPrincipal
        {
            get { return _idMaterialAcademicoPrincipal; }
            set { _idMaterialAcademicoPrincipal = value; }
        }

        public int IdMAterialAcademicoRelacion
        {
            get { return _idMAterialAcademicoRelacion; }
            set { _idMAterialAcademicoRelacion = value; }
        }

        public string TipoMaterialNombre
        {
            get { return _nombreTipoMaterial; }
            set { _nombreTipoMaterial = value; }
        }

        public string Codigo
        {
            get { return _codigo; }
            set { _codigo  = value; }
        }

        public string Titulo
        {
            get { return _titulo; }
            set { _titulo = value; }
        }

        public static MaterialRelacionado NuevoMaterial(object idMaterialAcademicoPrincipal, object idMAterialAcademicoRelacion, object tipoMaterialNombre, object codigo, object titulo )
        {
            MaterialRelacionado _new = new MaterialRelacionado();
            _new.IdMaterialAcademicoPrincipal = int.Parse(idMaterialAcademicoPrincipal.ToString());
            _new.IdMAterialAcademicoRelacion = int.Parse(idMAterialAcademicoRelacion.ToString());
            _new.TipoMaterialNombre =  tipoMaterialNombre.ToString();
            _new._titulo = titulo.ToString();
            _new.Codigo = codigo.ToString();

            return _new;
        }
    }
}
