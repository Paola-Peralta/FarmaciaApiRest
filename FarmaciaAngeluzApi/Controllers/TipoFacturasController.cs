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
    public class TipoFacturasController : ApiController
    {
        private FarmaciaContext db = new FarmaciaContext();

        // GET: api/TipoFacturas
        public IQueryable<TipoFactura> GetTipoFacturas()
        {
            return db.TipoFacturas;
        }

        // GET: api/TipoFacturas/5
        [ResponseType(typeof(TipoFactura))]
        public IHttpActionResult GetTipoFactura(int id)
        {
            TipoFactura tipoFactura = db.TipoFacturas.Find(id);
            if (tipoFactura == null)
            {
                return NotFound();
            }

            return Ok(tipoFactura);
        }

        // PUT: api/TipoFacturas/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutTipoFactura(int id, TipoFactura tipoFactura)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != tipoFactura.id)
            {
                return BadRequest();
            }

            db.Entry(tipoFactura).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TipoFacturaExists(id))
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

        // POST: api/TipoFacturas
        [ResponseType(typeof(TipoFactura))]
        public IHttpActionResult PostTipoFactura(TipoFactura tipoFactura)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.TipoFacturas.Add(tipoFactura);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = tipoFactura.id }, tipoFactura);
        }

        // DELETE: api/TipoFacturas/5
        [ResponseType(typeof(TipoFactura))]
        public IHttpActionResult DeleteTipoFactura(int id)
        {
            TipoFactura tipoFactura = db.TipoFacturas.Find(id);
            if (tipoFactura == null)
            {
                return NotFound();
            }

            db.TipoFacturas.Remove(tipoFactura);
            db.SaveChanges();

            return Ok(tipoFactura);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool TipoFacturaExists(int id)
        {
            return db.TipoFacturas.Count(e => e.id == id) > 0;
        }
    }
}