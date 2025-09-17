using AccountingSoftware.Models;
using AccountingSoftware.Models.DTO;
using AccountingSoftware.Services.Interfaces;
using System.Web.Http;

namespace AccountingSoftware.Controllers
{
    [RoutePrefix("api/journalentryline")]
    public class JournalEntryLineController : ApiController
    {
        private readonly IJournalEntryLineService _service;

        public JournalEntryLineController(IJournalEntryLineService service)
        {
            _service = service;
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var result = _service.GetJournalEntryLineById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

  

        [HttpGet, Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(_service.GetAllJournalEntryLines());
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] JournalEntryLine entryLine)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = _service.CreateJournalEntryLine(entryLine);
            return Created($"api/journalentryline/{created.LineID}", created);
        }

        [HttpGet, Route("by-journal/{journalId:int}")]
        public IHttpActionResult GetByJournalId(int journalId)
        {
            return Ok(_service.GetJournalEntryLinesByJournalId(journalId));
        }
    }
}
