using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using AccountingSoftware.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Description;

namespace AccountingSoftware.Controllers
{
    [RoutePrefix("api/journalentry")]
    public class JournalEntryController : ApiController
    {
        private readonly IJournalEntryService _service;

        public JournalEntryController(IJournalEntryService service)
        {
            _service = service;
        }

        [HttpGet, Route("{id:long}")]
        [ResponseType(typeof(JournalEntryDTO))]
        public IHttpActionResult GetById(long id)
        {
            var result = _service.GetJournalEntryById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet, Route("")]
        [ResponseType(typeof(List<JournalEntryDTO>))]
        public IHttpActionResult GetAll()
        {
            return Ok(_service.GetAllJournalEntries());
        }

        [HttpPost, Route("")]
        [ResponseType(typeof(JournalEntryDTO))]
        public IHttpActionResult Create([FromBody] AddJournalEntryDTO entry)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = _service.CreateJournalEntry(entry);
            if(created != null)
            {
                return Created($"api/journalentry/{created.JournalID}", created);
            }

            return BadRequest("Failed To Create a Journal Entry");
        }

        [HttpGet, Route("by-journalno/{journalNo}")]
        [ResponseType(typeof(JournalEntryDTO))]
        public IHttpActionResult GetByJournalNo(string journalNo)
        {
            var result = _service.GetJournalEntryByJournalNo(journalNo);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet, Route("by-date/{entryDate:datetime}")]
        [ResponseType(typeof(List<JournalEntryDTO>))]
        public IHttpActionResult GetByEntryDate(DateTime entryDate)
        {
            return Ok(_service.GetJournalEntryByEntryDate(entryDate));
        }

        [HttpGet, Route("by-daterange")]
        [ResponseType(typeof(List<JournalEntryDTO>))]
        public IHttpActionResult GetByDateRange([FromUri] DateTime startDate, [FromUri] DateTime endDate)
        {
            return Ok(_service.GetJournalEntryByDateRange(startDate, endDate));
        }
    }
}
