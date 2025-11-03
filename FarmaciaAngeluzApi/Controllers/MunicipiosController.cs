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
    public class MunicipiosController : ApiController
    {
        private FarmaciaContext db = new FarmaciaContext();

        // GET: api/Municipios
        public IQueryable<Municipio> GetMunicipios()
        {
            return db.Municipios;
        }

        // GET: api/Municipios/5
        [ResponseType(typeof(Municipio))]
        public IHttpActionResult GetMunicipio(long id)
        {
            Municipio municipio = db.Municipios.Find(id);
            if (municipio == null)
            {
                return NotFound();
            }

            return Ok(municipio);
        }

        // PUT: api/Municipios/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutMunicipio(long id, Municipio municipio)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != municipio.id)
            {
                return BadRequest();
            }

            db.Entry(municipio).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MunicipioExists(id))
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

        // POST: api/Municipios
        [ResponseType(typeof(Municipio))]
        public IHttpActionResult PostMunicipio(Municipio municipio)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Municipios.Add(municipio);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = municipio.id }, municipio);
        }

        // DELETE: api/Municipios/5
        [ResponseType(typeof(Municipio))]
        public IHttpActionResult DeleteMunicipio(long id)
        {
            Municipio municipio = db.Municipios.Find(id);
            if (municipio == null)
            {
                return NotFound();
            }

            db.Municipios.Remove(municipio);
            db.SaveChanges();

            return Ok(municipio);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool MunicipioExists(long id)
        {
            return db.Municipios.Count(e => e.id == id) > 0;
        }
    }
}