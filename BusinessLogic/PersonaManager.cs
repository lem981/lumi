using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Lumini.BusinessEntities;
using Lumini.DataAccess;

namespace Lumini.BusinessLogic
{
	/// <summary>
	/// Logica de negocio para la entidad Persona
	/// </summary>
    public class PersonaManager : PersonaValidationLogic
	{
		private PersonaDataAccess _personaDataAccess = new PersonaDataAccess();

        #region Constantes CUIL

        const string PREFIJO_CUIL_HOMBRE = "20";
        const string PREFIJO_CUIL_MUJER = "27";
        const string PREFIJO_CUIL_OTROS = "30";
        const int LONGITUD_DOCUMENTO = 8;
        const int LONGITUD_PREFIJO = 2;

        const int FACTOR_PREFIJO_1 = 5;
        const int FACTOR_PREFIJO_2 = 4;
        const int FACTOR_DOCUMENTO_1 = 3;
        const int FACTOR_DOCUMENTO_2 = 2;
        const int FACTOR_DOCUMENTO_3 = 7;
        const int FACTOR_DOCUMENTO_4 = 6;
        const int FACTOR_DOCUMENTO_5 = 5;
        const int FACTOR_DOCUMENTO_6 = 4;
        const int FACTOR_DOCUMENTO_7 = 3;
        const int FACTOR_DOCUMENTO_8 = 2;

        const int NUMERO_DIVISION_ENTERA = 11;

        #endregion Constantes CUIL

        /// <summary>
		/// Retorna un objeto <see cref="Persona"/>, segun su primary key.
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Persona" /></param>
		/// <returns>Un objeto <see cref="Persona"/>.</returns>
		public Persona Get(int id)
		{
			return this._personaDataAccess.Get(id);;
		}

        /// <summary>
        /// Retorno las personas asocias el materia academico
        /// </summary>
        /// <param name="materialAcademico"></param>
        /// <returns></returns>
        public List<Persona> GetByMaterialAcademico(MaterialAcademico materialAcademico)
        {
            if( materialAcademico.Id ==0 )
                return (new List<Persona>());

            return (new PersonaDataAccess()).GetByMaterialAcademico(materialAcademico.Id);
        }

        /// <summary>
        /// Retorno la persona para el filtro de autocompletar
        /// </summary>
        /// <param name="personas"></param>
        /// <param name="valor"></param>
        /// <returns></returns>
        public Persona GetSearchAutoCompletar(List<Persona> personas, string valor)
        { 
            var _result = from P in personas
                          where string.Format("{0}, {1} {2}", P.Apellidos, P.PrimerNombre, P.SegundoNombre).Replace(" ", string.Empty).Equals(valor.Replace(" ", string.Empty).Replace("\t", string.Empty))
                          select P;

            if( _result.Count()>0)
                return _result.ElementAt(0);

            return null;
        }


        /// <summary>
        /// Retorno la persona según nombre y apellido
        /// </summary>
        /// <param name="nombre"></param>
        /// <param name="apellido"></param>
        /// <returns></returns>
        public Persona GetbyNombreApellido(string nombre, string apellido)
        {
            var _res = from P in GetList()
                       where P.PrimerNombre.ToUpper().Contains(nombre.ToUpper())
                       && P.Apellidos.ToUpper().Contains(apellido.ToUpper())
                       select P;

            if(_res.Count()>0)
                return _res.ElementAt(0);

            return new Persona();
        }

        /// <summary>
        /// Retorno la lista de personas filtradas por el valor
        /// </summary>
        /// <param name="list"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public List<Persona> GetByFilter(List<Persona> list, string value)
        {
            if (value.Equals(string.Empty))
                return list;

            var _result = from P in list
                          where P.Apellidos.ToUpper().Contains(value.ToUpper())
                          || P.PrimerNombre.ToUpper().Contains(value.ToUpper())
                          || P.SegundoNombre.ToUpper().Contains(value.ToUpper())
                          orderby P.Apellidos
                          select P;

            return _result.Cast<Persona>().ToList();
        }
		
		/// <summary>
		/// Retorna un objeto <see cref="ICollection{T}"/>, con todos los/as Persona.
		/// </summary>
		/// <returns>Un objeto <see cref="ICollection{T}"/>.</returns>
		public ICollection<Persona> List()
		{
			return this._personaDataAccess.List();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Persona.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
	    public List<Persona> GetList()
		{
			return this._personaDataAccess.GetList();
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Persona.
		/// insertando en la coleccion el objeto pasado por parametro
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Persona> GetList(string value, string text)
	        {
			return this._personaDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Persona.
		/// insertando en la coleccion el objeto que represeanta el item todos seleccionados
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Persona> GetListWithAllItem()
	        {
			return this._personaDataAccess.GetList("-1", "<Todos>");
		}

		/// <summary>
		/// Retorna un objeto List generico, con todos los/as Persona.
		/// </summary>
		/// <returns>Un objeto List generico.</returns>
		public List<Persona> GetList(string valueMember, string displayMember, string value, string text)
		{
			_personaDataAccess.displayMember = displayMember;
			_personaDataAccess.valueMember = valueMember;
			return this._personaDataAccess.GetList(value, text);
		}

		/// <summary>
		/// Retorna un objeto <see cref="DataSet"/>, con todos los/as Persona.
		/// </summary>
		/// <returns>Un objeto <see cref="DataSet"/>.</returns>
		public DataSet GetDataSet(string nombreApellido)
		{
            return this._personaDataAccess.GetDataSet(nombreApellido);
		}

        /// <summary>
        /// Pasar el usuario sin dominio
        /// </summary>
        /// <param name="usuarioNombre"></param>
        /// <returns></returns>
        public Persona GetByUsuarioNT(string usuarioNombre)
        {
            var _res = from p in GetList()
                       where p.UsuarioNT.ToUpper().Equals(usuarioNombre.ToUpper())
                       select p;

            if (_res.Count() > 0)
                return _res.ElementAt(0);

            return new Persona();
        }
		
		/// <summary>
		/// Inserta un objeto <see cref="Persona"/> en la base de datos.
		/// <seealso cref="Update"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="persona">El objeto <see cref="Persona"/> a insertar.</param>
		public void Insert(Persona persona)
		{
            ValidationLogic(persona);
            this._personaDataAccess.Insert(persona);
		}
		
		/// <summary>
		/// Actualiza un objeto <see cref="Persona"/> en la base de datos.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Delete"/>
		/// </summary>
		/// <param name="persona">El objeto <see cref="Persona"/> a actualizar.</param>
		public void Update(Persona persona)
		{
            ValidationLogic(persona);
            int rowsAffected = this._personaDataAccess.Update(persona);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
		
		/// <summary>
		/// Elimina un objeto <see cref="Persona"/> de la base de datos segun su primary key.
		/// <seealso cref="Insert"/>
		/// <seealso cref="Update"/>
		/// </summary>
		/// <param name="id">El atributo Id del objeto <see cref="Persona" /></param>
		public void Delete(int id)
		{
			int rowsAffected = this._personaDataAccess.Delete(id);
			if (rowsAffected < 1)
				throw new DBConcurrencyException();
		}
        
        /// <summary>
        /// Genero el número de cuil según los parametros requeridos
        /// </summary>
        /// <param name="numDocumento"></param>
        /// <param name="sexo"></param>
        /// <param name="idPais"></param>
        /// <returns></returns>
        public string CrearNumeroCUIL(object numDocumento, object sexo, object idPais)
        {
            string cuil = string.Empty;
            bool hombre = false;
            bool mujer = false;
            char[] valoresDocumento;
            string prefijo = string.Empty;
            char[] valoresPrefijo = null;

            // Esta variable guarda el valor de la suma de todos los productos
            int sumaProductos = 0;
            // Esta variable guarda el valor del resto de la división entera al número indicado
            int restoDivision = 0;
            // Esta variable guarda el valor de la diferencia entre el número indicado y resto de la división del mismo
            int diferenciaRestoDivision = 0;
            // Esta variable guarda el codigo que permite verificar el cuil
            int codigoVerificador = 0;

            // Aca valido que el sexo, documento y pais sean datos numèricos
            int result1, result2;
            long result3;
            if (Int32.TryParse(sexo.ToString(), out result1) && Int32.TryParse(idPais.ToString(), out result2) && Int64.TryParse(numDocumento.ToString(), out result3))
            {

                // Aca me fijo si es hombre, y si es mujer
                hombre = (Convert.ToInt32(sexo.ToString()) == Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_MASCULINO)));
                mujer = (Convert.ToInt32(sexo.ToString()) == Convert.ToInt32(WebConfigEntity.GetValueByKay(KEYs.ID_SEXO_RH_FEMENINO)));

                // Aca calculo el prefijo
                if (hombre)
                    prefijo = PREFIJO_CUIL_HOMBRE;
                else if (mujer)
                    prefijo = PREFIJO_CUIL_MUJER;
                else
                    prefijo = PREFIJO_CUIL_OTROS;
                valoresPrefijo = prefijo.ToCharArray();
                // Aca obtengo la lista de digitos del documento
                valoresDocumento = numDocumento.ToString().ToCharArray();

                // Aca valido los parametros de entrada para procesar, si es hombre o mujer, si es argentino, la longitud del documento y la del prefijo
                if (
                    (hombre || mujer)
                    && idPais.ToString().Equals(WebConfigEntity.GetValueByKay(KEYs.ID_PAIS_ARGENTINA).ToString())
                    && numDocumento.ToString().Length == LONGITUD_DOCUMENTO
                    && valoresPrefijo.Length == LONGITUD_PREFIJO)
                {

                    // Aca acumulo los productos de los dígitos del prefijo y del documento
                    sumaProductos += Convert.ToInt32(valoresPrefijo[0].ToString()) * FACTOR_PREFIJO_1;
                    sumaProductos += Convert.ToInt32(valoresPrefijo[1].ToString()) * FACTOR_PREFIJO_2;
                    sumaProductos += Convert.ToInt32(valoresDocumento[0].ToString()) * FACTOR_DOCUMENTO_1;
                    sumaProductos += Convert.ToInt32(valoresDocumento[1].ToString()) * FACTOR_DOCUMENTO_2;
                    sumaProductos += Convert.ToInt32(valoresDocumento[2].ToString()) * FACTOR_DOCUMENTO_3;
                    sumaProductos += Convert.ToInt32(valoresDocumento[3].ToString()) * FACTOR_DOCUMENTO_4;
                    sumaProductos += Convert.ToInt32(valoresDocumento[4].ToString()) * FACTOR_DOCUMENTO_5;
                    sumaProductos += Convert.ToInt32(valoresDocumento[5].ToString()) * FACTOR_DOCUMENTO_6;
                    sumaProductos += Convert.ToInt32(valoresDocumento[6].ToString()) * FACTOR_DOCUMENTO_7;
                    sumaProductos += Convert.ToInt32(valoresDocumento[7].ToString()) * FACTOR_DOCUMENTO_8;

                    // Aca calculo el resto de la división entera
                    restoDivision = sumaProductos % NUMERO_DIVISION_ENTERA;

                    // Aca calculo la diferencia entre el número indicado y resto de la división del mismo
                    diferenciaRestoDivision = NUMERO_DIVISION_ENTERA - restoDivision;

                    if (diferenciaRestoDivision == 11)
                        codigoVerificador = 0;
                    else if (diferenciaRestoDivision == 10)
                        codigoVerificador = 9;
                    else
                        codigoVerificador = diferenciaRestoDivision;

                    cuil = prefijo + "-" + numDocumento.ToString() + "-" + codigoVerificador.ToString();
                }
            }


            return cuil;
        }
	}
}