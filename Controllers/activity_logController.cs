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
    public class activity_logController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/activity_log
        public IQueryable<activity_log> Getactivity_log()
        {
            return db.activity_log;
        }

        // GET: api/activity_log/5
        [ResponseType(typeof(activity_log))]
        public IHttpActionResult Getactivity_log(int id)
        {
            activity_log activity_log = db.activity_log.Find(id);
            if (activity_log == null)
            {
                return NotFound();
            }

            return Ok(activity_log);
        }

        // PUT: api/activity_log/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putactivity_log(int id, activity_log activity_log)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != activity_log.id)
            {
                return BadRequest();
            }

            db.Entry(activity_log).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!activity_logExists(id))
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

        // POST: api/activity_log
        [ResponseType(typeof(activity_log))]
        public IHttpActionResult Postactivity_log(activity_log activity_log)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.activity_log.Add(activity_log);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = activity_log.id }, activity_log);
        }

        // DELETE: api/activity_log/5
        [ResponseType(typeof(activity_log))]
        public IHttpActionResult Deleteactivity_log(int id)
        {
            activity_log activity_log = db.activity_log.Find(id);
            if (activity_log == null)
            {
                return NotFound();
            }

            db.activity_log.Remove(activity_log);
            db.SaveChanges();

            return Ok(activity_log);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool activity_logExists(int id)
        {
            return db.activity_log.Count(e => e.id == id) > 0;
        }
    }
}