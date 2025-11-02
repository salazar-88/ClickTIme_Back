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
using ClickTIme_Back.Models;

namespace ClickTIme_Back.Controllers
{
    public class bitacorasController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/bitacoras
        public IQueryable<bitacora> Getbitacoras()
        {
            return db.bitacoras;
        }

        // GET: api/bitacoras/5
        [ResponseType(typeof(bitacora))]
        public IHttpActionResult Getbitacora(int id)
        {
            bitacora bitacora = db.bitacoras.Find(id);
            if (bitacora == null)
            {
                return NotFound();
            }

            return Ok(bitacora);
        }

        // PUT: api/bitacoras/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putbitacora(int id, bitacora bitacora)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != bitacora.id)
            {
                return BadRequest();
            }

            db.Entry(bitacora).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!bitacoraExists(id))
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

        // POST: api/bitacoras
        [ResponseType(typeof(bitacora))]
        public IHttpActionResult Postbitacora(bitacora bitacora)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.bitacoras.Add(bitacora);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = bitacora.id }, bitacora);
        }

        // DELETE: api/bitacoras/5
        [ResponseType(typeof(bitacora))]
        public IHttpActionResult Deletebitacora(int id)
        {
            bitacora bitacora = db.bitacoras.Find(id);
            if (bitacora == null)
            {
                return NotFound();
            }

            db.bitacoras.Remove(bitacora);
            db.SaveChanges();

            return Ok(bitacora);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool bitacoraExists(int id)
        {
            return db.bitacoras.Count(e => e.id == id) > 0;
        }
    }
}