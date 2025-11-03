using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using FarmaciaAngeluzApi.Models;

namespace FarmaciaAngeluzApi.Controllers
{
    public class UnidadMedidasController : ApiController
    {
        private FarmaciaContext db = new FarmaciaContext();

        // GET: api/UnidadMedidas
        public IQueryable<UnidadMedida> GetUnidadMedidas()
        {
            return db.UnidadMedidas;
        }

        // GET: api/UnidadMedidas/5
        [ResponseType(typeof(UnidadMedida))]
        public IHttpActionResult GetUnidadMedida(long id)
        {
            UnidadMedida unidadMedida = db.UnidadMedidas.Find(id);
            if (unidadMedida == null)
            {
                return NotFound();
            }

            return Ok(unidadMedida);
        }

        // PUT: api/UnidadMedidas/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutUnidadMedida(long id, UnidadMedida unidadMedida)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != unidadMedida.id)
            {
                return BadRequest();
            }

            db.Entry(unidadMedida).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UnidadMedidaExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/UnidadMedidas
        [ResponseType(typeof(UnidadMedida))]
        public IHttpActionResult PostUnidadMedida(UnidadMedida unidadMedida)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.UnidadMedidas.Add(unidadMedida);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = unidadMedida.id }, unidadMedida);
        }

        // DELETE: api/UnidadMedidas/5
        [ResponseType(typeof(UnidadMedida))]
        public IHttpActionResult DeleteUnidadMedida(long id)
        {
            UnidadMedida unidadMedida = db.UnidadMedidas.Find(id);
            if (unidadMedida == null)
            {
                return NotFound();
            }

            db.UnidadMedidas.Remove(unidadMedida);
            db.SaveChanges();

            return Ok(unidadMedida);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool UnidadMedidaExists(long id)
        {
            return db.UnidadMedidas.Count(e => e.id == id) > 0;
        }
    }
}