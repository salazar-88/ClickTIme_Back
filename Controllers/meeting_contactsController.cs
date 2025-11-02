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
    public class meeting_contactsController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/meeting_contacts
        public IQueryable<meeting_contacts> Getmeeting_contacts()
        {
            return db.meeting_contacts;
        }

        // GET: api/meeting_contacts/5
        [ResponseType(typeof(meeting_contacts))]
        public IHttpActionResult Getmeeting_contacts(int id)
        {
            meeting_contacts meeting_contacts = db.meeting_contacts.Find(id);
            if (meeting_contacts == null)
            {
                return NotFound();
            }

            return Ok(meeting_contacts);
        }

        // PUT: api/meeting_contacts/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putmeeting_contacts(int id, meeting_contacts meeting_contacts)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != meeting_contacts.id)
            {
                return BadRequest();
            }

            db.Entry(meeting_contacts).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!meeting_contactsExists(id))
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

        // POST: api/meeting_contacts
        [ResponseType(typeof(meeting_contacts))]
        public IHttpActionResult Postmeeting_contacts(meeting_contacts meeting_contacts)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.meeting_contacts.Add(meeting_contacts);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = meeting_contacts.id }, meeting_contacts);
        }

        // DELETE: api/meeting_contacts/5
        [ResponseType(typeof(meeting_contacts))]
        public IHttpActionResult Deletemeeting_contacts(int id)
        {
            meeting_contacts meeting_contacts = db.meeting_contacts.Find(id);
            if (meeting_contacts == null)
            {
                return NotFound();
            }

            db.meeting_contacts.Remove(meeting_contacts);
            db.SaveChanges();

            return Ok(meeting_contacts);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool meeting_contactsExists(int id)
        {
            return db.meeting_contacts.Count(e => e.id == id) > 0;
        }
    }
}