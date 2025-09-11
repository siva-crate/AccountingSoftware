using AccountingSoftware.Models.DTO;
using AccountingSoftware.Services.Interfaces;
using System.Web.Http;

namespace AccountingSoftware.Controllers
{
    [RoutePrefix("api/chartofaccounts")]
    public class ChartOfAccountsController : ApiController
    {
        private readonly IChartOfAccountsService _service;

        public ChartOfAccountsController(IChartOfAccountsService service)
        {
            _service = service;
        }

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById( int id)
        {
            var result = _service.GetAccountById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }


        [HttpGet, Route("by-code/{accountCode:int}")]
        public IHttpActionResult GetByAccountCode( int accountCode)
        {
            var result = _service.GetAccountDetails(accountCode);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet, Route("search")]
        public IHttpActionResult GetByDateRange([FromUri] int? id=null, [FromUri] int? accountCode=null)
        {
            if (id  != null)
            {
                return Ok("Id");
            }else if (accountCode.HasValue)
            {
                return Ok("AccountCode");
            }
                return Ok("Called");
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll() // [FromUri] int id, [FromUri] int accountCode
        {
            //if (id != null)
            //{
            //    var result = _service.GetAccountById(id);
            //    if (result == null) return NotFound();
            //    return Ok(result);
            //}
            //else if (accountCode != null)
            //{
            //    var result = _service.GetAccountDetails(accountCode);
            //    if (result == null) return NotFound();
            //    return Ok(result);
            //}


            return Ok(_service.GetAllAccounts());
           
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create([FromBody] ChartOfAccountsDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = _service.CreateAccount(dto);
            if (created != null)
            {
                return Created($"api/chartofaccounts/{created.AccountID}", created);
            }
            return BadRequest("Check the details , AccoutCode | AccountName already existed !!  try again.");
        }
    }
}
