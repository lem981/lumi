
using System;
using System.Data;

namespace Lumini.BusinessEntities
{
  /// <summary>
  /// Entidad de negocio MaterialAcademicoRelacionado
  /// </summary>
	[Serializable]
	public class MaterialAcademicoRelacionado : BusinessEntityComponent
	{
		int _id;
		int _idMaterialAcademicoPrincipal;
		int _idMAterialAcademicoRelacion;
		

		
		/// <summary>
		/// Retorna o Asigna el atributo Id.
		/// </summary>
		/// <value>El atributo Id.</value>
		public int Id
		{
			get{ return _id;}
			set{ _id = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdMaterialAcademicoPrincipal.
		/// </summary>
		/// <value>El atributo IdMaterialAcademicoPrincipal.</value>
		public int IdMaterialAcademicoPrincipal
		{
			get{ return _idMaterialAcademicoPrincipal;}
			set{ _idMaterialAcademicoPrincipal = value;}
		}
		
		/// <summary>
		/// Retorna o Asigna el atributo IdMAterialAcademicoRelacion.
		/// </summary>
		/// <value>El atributo IdMAterialAcademicoRelacion.</value>
		public int IdMAterialAcademicoRelacion
		{
			get{ return _idMAterialAcademicoRelacion;}
			set{ _idMAterialAcademicoRelacion = value;}
		}
		
	}
}