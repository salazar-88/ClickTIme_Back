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
    public class prospectsController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/prospects
        public IQueryable<prospect> Getprospects()
        {
            return db.prospects;
        }

        // GET: api/prospects/5
        [ResponseType(typeof(prospect))]
        public IHttpActionResult Getprospect(int id)
        {
            prospect prospect = db.prospects.Find(id);
            if (prospect == null)
            {
                return NotFound();
            }

            return Ok(prospect);
        }

        // PUT: api/prospects/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putprospect(int id, prospect prospect)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != prospect.id)
            {
                return BadRequest();
            }

            db.Entry(prospect).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!prospectExists(id))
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

        // POST: api/prospects
        [ResponseType(typeof(prospect))]
        public IHttpActionResult Postprospect(prospect prospect)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.prospects.Add(prospect);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = prospect.id }, prospect);
        }

        // DELETE: api/prospects/5
        [ResponseType(typeof(prospect))]
        public IHttpActionResult Deleteprospect(int id)
        {
            prospect prospect = db.prospects.Find(id);
            if (prospect == null)
            {
                return NotFound();
            }

            db.prospects.Remove(prospect);
            db.SaveChanges();

            return Ok(prospect);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool prospectExists(int id)
        {
            return db.prospects.Count(e => e.id == id) > 0;
        }
    }
}