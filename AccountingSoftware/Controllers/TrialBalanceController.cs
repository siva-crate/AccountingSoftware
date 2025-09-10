using AccountingSoftware.Services.Interfaces;
using System;
using System.Web.Http;

namespace AccountingSoftware.Controllers
{
    [RoutePrefix("api/trial-balance")]
    public class TrialBalanceController : ApiController
    {
        private readonly IAccountService _accountService;

        public TrialBalanceController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetTrialBalance() //[FromUri] DateTime asOnDate
        {
            bool isBalanced = _accountService.CalculateTrialBalance();
            return Ok(isBalanced);
        }

        [HttpGet, Route("")]
        public IHttpActionResult GetTrailBalanceByDate([FromUri] DateTime startDate,[FromUri] DateTime endDate)
        {
            return Ok("Calling Trail Balance");
        }

    }
}