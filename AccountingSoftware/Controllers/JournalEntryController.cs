using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using AccountingSoftware.Services.Interfaces;
using System;
using System.Web.Http;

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
        public IHttpActionResult GetById(long id)
        {
            var result = _service.GetJournalEntryById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(_service.GetAllJournalEntries());
        }

        [HttpPost, Route("")]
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
        public IHttpActionResult GetByJournalNo(string journalNo)
        {
            var result = _service.GetJournalEntryByJournalNo(journalNo);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet, Route("by-date/{entryDate:datetime}")]
        public IHttpActionResult GetByEntryDate(DateTime entryDate)
        {
            return Ok(_service.GetJournalEntryByEntryDate(entryDate));
        }

        [HttpGet, Route("by-daterange")]
        public IHttpActionResult GetByDateRange([FromUri] DateTime startDate, [FromUri] DateTime endDate)
        {
            return Ok(_service.GetJournalEntryByDateRange(startDate, endDate));
        }

        [HttpGet,Route("by-row")]
        public IHttpActionResult GetByJournalEntryRow()
        {
            return Ok(_service.GetByJournalEntryRows());
        }
    }
}
