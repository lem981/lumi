using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Lumini.BusinessEntities.Envios;
using Lumini.DataAccess.Envios;
using System.Data;
using System.Collections;
using System.IO;

namespace Lumini.BusinessLogic.Envios
{
    public class EnviosMockService
    {

        private BloqueDataAccess _bloqueDataAccess = new BloqueDataAccess();

        /// <summary>
        /// Retorna un objeto <see cref="MaterialExtracurricular"/>, segun su primary key.
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="MaterialExtracurricular" /></param>
        /// <returns>Un objeto <see cref="MaterialExtracurricular"/>.</returns>
        public Bloque Get(int EnvioId, int BloqueId)
        {
            return this._bloqueDataAccess.Get(EnvioId, BloqueId);
        }

        /// <summary>
        /// Retorna un objeto List generico, con todos los/as MaterialExtracurricular.
        /// </summary>
        /// <returns>Un objeto List generico.</returns>
        public List<Bloque> GetList(int EnvioId)
        {
            List<Bloque> bloques = this._bloqueDataAccess.GetList(EnvioId);

            if (bloques == null)
                return null;

            var am = new ActividadManager();
            foreach (Bloque b in bloques)
            {
                b.Actividades = am.GetList(b);

            }

            return bloques;
        }

        //RR:METODO PARCIAL PARA LLENAR GRILLA
        public Envio GetFakeEnvio(int IdLineaPrograma, int IdPrograma, int IdEdicion, int IdModulo, int? IdMateria)
        {
            Envio retVal = new Envio();

            for (int h = 1; h <= 5; h++)
            {
                Bloque bloque = new Bloque();
                //bloque.IdBloque = h;
                if (h % 2 == 0)
                {
                    bloque.Materia = "Análisis Financiero";
                }
                else
                {
                    bloque.Materia = "Análisis de situaciones de negocio";
                }

                bloque.Titulo = "bloque de integrales";
                bloque.Turno = h;
                bloque.Terminado = true;
                if (h % 2 == 0)
                {
                    bloque.Fecha = DateTime.Now.Date.AddDays(h);
                }
                else
                {
                    bloque.Fecha = DateTime.Now.Date;
                }

                for (int j = 0; j < 3; j++)
                {
                    Actividad actividad = new Actividad();

                    for (int i = 0; i < 5; i++)
                    {
                        Material material = new Material();

                        material.FechaDeUso = DateTime.Now.AddDays(i + h + 1);

                        
                        material.Codigo = "UN-IAE-" + i;
                        material.Titulo = "MaterialDemo" + i;
                        if (i % 2 == 0)
                        {
                            if (i == 0)
                            {
                                material.Tipo = "NotaTecnica";
                                material.NombreAdjunto =null;
                                material.ReferenciaAlDocumento = null;
                                material.EnCarpeta = true;
                                material.AdjuntoOriginal = "AdjuntoDeLumini.pdf";
                                material.IdSiplac = 90213;
                            }
                            else
                            {
                                if (i == 2)
                                {
                                    material.Tipo = "Caso";
                                    material.NombreAdjunto = "notaCaso.pdf";
                                    material.ReferenciaAlDocumento = "C:\\Temp\\EnvioDigital\\hola.pdf";
                                    material.EnCarpeta = true;
                                    material.AdjuntoOriginal = "AdjuntoDeLumini.pdf";
                                    material.IdSiplac = 90213;
                                }
                                else
                                {
                                    material.Tipo = "Artículo";
                                    material.NombreAdjunto = null;
                                    material.EnCarpeta = false;
                                    material.AdjuntoOriginal = "AdjuntoDeLumini.pdf";
                                    material.ReferenciaAlDocumento = null;
                                    material.IdSiplac = 90216;
                                }

                            }

                            material.Origen = "IAE";
                            material.LinkExterno = String.Empty;
                        }
                        else
                        {
                            if (i == 3)
                            {

                                material.Origen = "HBS";
                                material.Tipo = "Artículo";
                                material.LinkExterno = "http://www.oneharvardpagewithlongname.com/thisisanotherpage/intherootoftheserver/anotherpath/finallymypage.aspx";
                                material.EnCarpeta = false;
                                material.ReferenciaAlDocumento = null;
                                material.NombreAdjunto = null; 
                                material.IdSiplac = 90213;
                            }
                            else
                            {
                                material.Origen = "Externo";
                                material.Tipo = "Nota Técnica";
                                material.LinkExterno = String.Empty;
                                material.EnCarpeta = true;
                                material.ReferenciaAlDocumento = null;
                                material.NombreAdjunto = "ArchivoAdjuntado.pdf";
                                material.IdSiplac = 90213;
                                material.AdjuntoOriginal = "ArchivoExternoEnLumini.pdf";
                            }
                        }
                        material.IsDeletingFile = false;
                        actividad.Materiales.Add(material);
                    }
                    bloque.Actividades.Add(actividad);
                }



                retVal.Destinatarios = GetListDestinatario();

                retVal.Bloques.Add(bloque);
            }


            return retVal;
        }

        private List<Destinatario> GetListDestinatario()
        {
            List<Destinatario> destinatarios = new List<Destinatario>();

            for (int i = 0; i < 10; i++)
            {
                Destinatario d = new Destinatario();
                new ReflectionManager().setId(d, "Documento", i.ToString());
                new ReflectionManager().setId(d, "TipoDocumento", "DNI");

                //d.Activo = i > 5;
                d.Nombre = "pepe";
                d.SegundoNombre = "leandro";
                d.Apellido = "Gomez" + i;
                d.EMail = "agustin@gmail.com";
                d.SetUnModified();
                destinatarios.Add(d);
            }

            return destinatarios;
        }
        /// <summary>
        /// Actualiza un objeto <see cref="Bloque"/> en la base de datos.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Delete"/>
        /// </summary>
        /// <param name="bloque">El objeto <see cref="Bloque"/> a actualizar.</param>
        public void InsertOrUpdate(Bloque bloque)
        {
            if (bloque.IdBloque != -1)
            {
                if (bloque.Modified)
                    this._bloqueDataAccess.Update(bloque);
            }
            else
            {
                int id = this._bloqueDataAccess.Insert(bloque);
                new ReflectionManager().setIdInAllElements(bloque, "IdBloque", id);
            }

            var am = new ActividadManager();
            bloque.Actividades.ForEach(a => am.InsertOrUpdate(a));
            bloque.SetUnModified();
        }

        /// <summary>
        /// Elimina un objeto <see cref="BloquePedido"/> de la base de datos segun su primary key.
        /// <seealso cref="Insert"/>
        /// <seealso cref="Update"/>
        /// </summary>
        /// <param name="id">El atributo Id del objeto <see cref="BloquePedido" /></param>
        public void Delete(int id)
        {
            int rowsAffected = this._bloqueDataAccess.Delete(id);
            if (rowsAffected < 1)
                throw new DBConcurrencyException();
        }

    }
}

