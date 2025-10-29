using CoreBankingTest.CORE.Entities;
using CoreBankingTest.CORE.Models;
using CoreBankingTest.CORE.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBankingTest.CORE.Interfaces
{
    public interface IAccountRepository

    {
        Task<Account> GetByIdAsync(AccountId accountid);
        Task<Account> GetByAccountNumberAsync(AccountNumber accountNumber);

        Task <IEnumerable<Account>> GetByCustomerIdAsync(CustomerId customerId);
        Task<List<Account>> GetAllAsync();
        Task AddAsync(Account account);
        Task UpdateAsync(Account account);
        Task<bool> AccountNumberExistAsync(AccountNumber accountnumber);


        //AccountModel GetById(int id);
        //IEnumerable<AccountModel> GetAll();
        //void Add(AccountModel account);
    }
}
