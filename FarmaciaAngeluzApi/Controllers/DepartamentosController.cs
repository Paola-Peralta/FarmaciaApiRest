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
    public class DepartamentosController : ApiController
    {
        private FarmaciaContext db = new FarmaciaContext();

        // GET: api/Departamentos
        public IQueryable<Departamento> GetDepartamentoes()
        {
            return db.Departamentoes;
        }

        // GET: api/Departamentos/5
        [ResponseType(typeof(Departamento))]
        public IHttpActionResult GetDepartamento(long id)
        {
            Departamento departamento = db.Departamentoes.Find(id);
            if (departamento == null)
            {
                return NotFound();
            }

            return Ok(departamento);
        }

        // PUT: api/Departamentos/5
        [ResponseType(typeof(void))]
        public IHttpActionResult PutDepartamento(long id, Departamento departamento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != departamento.id)
            {
                return BadRequest();
            }

            db.Entry(departamento).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DepartamentoExists(id))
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

        // POST: api/Departamentos
        [ResponseType(typeof(Departamento))]
        public IHttpActionResult PostDepartamento(Departamento departamento)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.Departamentoes.Add(departamento);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = departamento.id }, departamento);
        }

        // DELETE: api/Departamentos/5
        [ResponseType(typeof(Departamento))]
        public IHttpActionResult DeleteDepartamento(long id)
        {
            Departamento departamento = db.Departamentoes.Find(id);
            if (departamento == null)
            {
                return NotFound();
            }

            db.Departamentoes.Remove(departamento);
            db.SaveChanges();

            return Ok(departamento);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool DepartamentoExists(long id)
        {
            return db.Departamentoes.Count(e => e.id == id) > 0;
        }
    }
}