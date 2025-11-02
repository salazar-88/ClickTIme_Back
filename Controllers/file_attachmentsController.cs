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
    public class file_attachmentsController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/file_attachments
        public IQueryable<file_attachments> Getfile_attachments()
        {
            return db.file_attachments;
        }

        // GET: api/file_attachments/5
        [ResponseType(typeof(file_attachments))]
        public IHttpActionResult Getfile_attachments(int id)
        {
            file_attachments file_attachments = db.file_attachments.Find(id);
            if (file_attachments == null)
            {
                return NotFound();
            }

            return Ok(file_attachments);
        }

        // PUT: api/file_attachments/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putfile_attachments(int id, file_attachments file_attachments)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != file_attachments.id)
            {
                return BadRequest();
            }

            db.Entry(file_attachments).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!file_attachmentsExists(id))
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

        // POST: api/file_attachments
        [ResponseType(typeof(file_attachments))]
        public IHttpActionResult Postfile_attachments(file_attachments file_attachments)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.file_attachments.Add(file_attachments);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = file_attachments.id }, file_attachments);
        }

        // DELETE: api/file_attachments/5
        [ResponseType(typeof(file_attachments))]
        public IHttpActionResult Deletefile_attachments(int id)
        {
            file_attachments file_attachments = db.file_attachments.Find(id);
            if (file_attachments == null)
            {
                return NotFound();
            }

            db.file_attachments.Remove(file_attachments);
            db.SaveChanges();

            return Ok(file_attachments);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool file_attachmentsExists(int id)
        {
            return db.file_attachments.Count(e => e.id == id) > 0;
        }
    }
}