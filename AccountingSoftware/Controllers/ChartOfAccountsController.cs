using AccountingSoftware.Models.DTO;
using AccountingSoftware.Services.Interfaces;
using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Description;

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
        [ResponseType(typeof(ChartOfAccountsDTO))]
        public IHttpActionResult GetById( int id)
        {
            var result = _service.GetAccountById(id);
            if (result == null) return NotFound();
            return Ok(result);
        }


        [HttpGet, Route("by-code/{accountCode:int}")]
        [ResponseType(typeof(ChartOfAccountsDTO))]
        public IHttpActionResult GetByAccountCode( int accountCode)
        {
            var result = _service.GetAccountDetails(accountCode);
            if (result == null) return NotFound();
            return Ok(result);
        }

        //[HttpGet, Route("search")]
        //public IHttpActionResult GetSearchFilterData([FromUri] int? id = null, [FromUri] int? accountCode = null)
        //{
        //    if (id != null)
        //    {
        //        var result = _service.GetAccountById(id.Value);
        //        if (result == null) return NotFound();
        //        return Ok(result);
        //    }
        //    else if (accountCode != null)
        //    {
        //        var result = _service.GetAccountDetails(accountCode.Value);
        //        if (result == null) return NotFound();
        //        return Ok(result);
        //    }
        //    return BadRequest();
        //}

        
        [HttpGet]
        [Route("")]
        [ResponseType(typeof(IEnumerable<ChartOfAccountsDTO>))]
        public IHttpActionResult GetAll() // [FromUri] int id, [FromUri] int accountCode
        {
            
            return Ok(_service.GetAllAccounts());
           
        }

        [HttpPost, Route("")]
        [ResponseType(typeof(ChartOfAccountsDTO))]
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
