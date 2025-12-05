using DemoBankApp.Extensions;
using DemoBankApp.Models;
using DemoBankApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DemoBankApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountSearchController : ControllerBase
    {
        private readonly ILogger<AccountSearchController> _logger;
        private readonly IAccountSearchService _accountSearchService;

        public AccountSearchController(ILogger<AccountSearchController> logger, IAccountSearchService accountSearchService)
        {
            _logger = logger;
            _accountSearchService = accountSearchService;
        }

        [HttpGet(Name = "GetAll")]
        public IEnumerable<string> GetAll()
        {
            var allAccounts = _accountSearchService.GetAllAccounts();
            return allAccounts.Select(a => a.GetFullName());
        }

        [HttpPost(Name = "Search")]
        public IEnumerable<AccountModel> Search(string inputString)
        {
            if (inputString.IsTaxNumber() || inputString.IsPassport() || inputString.IsIdCard())
            {
                return _accountSearchService.SearchByPersonalIdentifier(inputString);
            }
            else
            {
                return _accountSearchService.SearchByName(inputString);
            }
        }
    }
}
