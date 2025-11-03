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
    public class SucursalController : ApiController
    {
        private FarmaciaContext db = new FarmaciaContext();

        // GET: api/Sucursal
        public IQueryable<Sucursal> GetSucursals()
        {
            return db.Sucursals;
        }

        // GET: api/Sucursal/5
        [ResponseType(typeof(Sucursal))]
        public IHttpActionResult GetSucursal(long id)
        {
            Sucursal sucursal = db.Sucursals.Find(id);
            if (sucursal == null)
            {
                return NotFound();
            }

            return Ok(sucursal);
        }

        // PUT: api/Sucursal/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutSucursal(long id, Sucursal sucursal)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != sucursal.id)
            {
                return BadRequest();
            }

            db.Entry(sucursal).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SucursalExists(id))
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

        // POST: api/Sucursal
        [ResponseType(typeof(Sucursal))]
        public IHttpActionResult PostSucursal(Sucursal sucursal)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Sucursals.Add(sucursal);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = sucursal.id }, sucursal);
        }

        // DELETE: api/Sucursal/5
        [ResponseType(typeof(Sucursal))]
        public IHttpActionResult DeleteSucursal(long id)
        {
            Sucursal sucursal = db.Sucursals.Find(id);
            if (sucursal == null)
            {
                return NotFound();
            }

            db.Sucursals.Remove(sucursal);
            db.SaveChanges();

            return Ok(sucursal);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool SucursalExists(long id)
        {
            return db.Sucursals.Count(e => e.id == id) > 0;
        }
    }
}