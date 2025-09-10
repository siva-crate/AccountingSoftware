using AccountingSoftware.Models;
using AccountingSoftware.Services.Interfaces;
using System;
using System.Web.Http;

namespace AccountingSoftware.Controllers
{
    [RoutePrefix("api/ledger")]
    public class LedgerController : ApiController
    {
        private readonly ILedgerService _service;

        public LedgerController(ILedgerService service)
        {
            _service = service;
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var result = _service.GetLedgerById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(_service.GetAllLedgers());
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] Ledger ledger)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = _service.CreateLedgerAccount(ledger);
            return Created($"api/ledger/{created.LedgerID}", created);
        }

        [HttpGet, Route("by-journal/{journalId:int}")]
        public IHttpActionResult GetByJournalId(int journalId)
        {
            return Ok(_service.GetLedgersByJournalId(journalId));
        }

        [HttpGet, Route("by-account/{accountId:int}")]
        public IHttpActionResult GetByAccountId(int accountId)
        {
            return Ok(_service.GetLedgersByAccountId(accountId));
        }

        [HttpGet, Route("by-date/{entryDate:datetime}")]
        public IHttpActionResult GetByEntryDate(DateTime entryDate)
        {
            return Ok(_service.GetLedgersByEntryDate(entryDate));
        }

        [HttpGet, Route("by-daterange")]
        public IHttpActionResult GetByDateRange([FromUri] DateTime startDate, [FromUri] DateTime endDate)
        {
            return Ok(_service.GetLedgersByDateRange(startDate, endDate));
        }
    }
}
