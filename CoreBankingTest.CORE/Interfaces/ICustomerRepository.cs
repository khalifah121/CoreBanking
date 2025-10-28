using CoreBankingTest.CORE.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBankingTest.CORE.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer >GetById (Guid customerId);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task AddAsync (Customer customer);
        Task UpdateAsync (Customer customer);
        Task<bool> ExistAsync (Guid customerId);
    }
}
