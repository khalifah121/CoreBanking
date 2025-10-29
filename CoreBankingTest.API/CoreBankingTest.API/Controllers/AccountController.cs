using CoreBankingTest.CORE.Interfaces;
using CoreBankingTest.CORE.Models;
using CoreBankingTest.CORE.ValueObjects;
using Microsoft.AspNetCore.Mvc;

namespace CoreBankingTest.API.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository _accountRepository;

        public AccountController(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }


        [HttpGet]
        public IActionResult GetAllAccounts()
        {
            var accounts = _accountRepository.GetAllAsync();
            return Ok(accounts);
        }

      

        [HttpGet("{id}")]

        public IActionResult GetAccount(Guid id)
        {
            var account = AccountId.Create(id);
            if (account == null)
            {
                return NotFound($"Account with the Id {id} not found");

            }
            return Ok(account);

        }
    }
}
