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
using FarmaciaAngeluzApi.Models.Catalogos;

namespace FarmaciaAngeluzApi.Controllers
{
    public class TipoComprasController : ApiController
    {
        private FarmaciaContext db = new FarmaciaContext();

        // GET: api/TipoCompras
        public IQueryable<TipoCompra> GetTipoCompras()
        {
            return db.TipoCompras;
        }

        // GET: api/TipoCompras/5
        [ResponseType(typeof(TipoCompra))]
        public IHttpActionResult GetTipoCompra(int id)
        {
            TipoCompra tipoCompra = db.TipoCompras.Find(id);
            if (tipoCompra == null)
            {
                return NotFound();
            }

            return Ok(tipoCompra);
        }

        // PUT: api/TipoCompras/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutTipoCompra(int id, TipoCompra tipoCompra)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != tipoCompra.id)
            {
                return BadRequest();
            }

            db.Entry(tipoCompra).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoCompraExists(id))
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

        // POST: api/TipoCompras
        [ResponseType(typeof(TipoCompra))]
        public IHttpActionResult PostTipoCompra(TipoCompra tipoCompra)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.TipoCompras.Add(tipoCompra);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = tipoCompra.id }, tipoCompra);
        }

        // DELETE: api/TipoCompras/5
        [ResponseType(typeof(TipoCompra))]
        public IHttpActionResult DeleteTipoCompra(int id)
        {
            TipoCompra tipoCompra = db.TipoCompras.Find(id);
            if (tipoCompra == null)
            {
                return NotFound();
            }

            db.TipoCompras.Remove(tipoCompra);
            db.SaveChanges();

            return Ok(tipoCompra);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool TipoCompraExists(int id)
        {
            return db.TipoCompras.Count(e => e.id == id) > 0;
        }
    }
}