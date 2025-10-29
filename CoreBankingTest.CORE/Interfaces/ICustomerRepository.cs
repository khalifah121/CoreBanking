using CoreBankingTest.CORE.Entities;
using CoreBankingTest.CORE.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CoreBankingTest.CORE.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer >GetByIdAsync (CustomerId customerId);
        Task<IEnumerable<Customer>> GetAllAsync();
        Task AddAsync (Customer customer);
        Task UpdateAsync (Customer customer);
        Task<bool> ExistAsync (CustomerId customerId);
    }
}
//Data Source = DESKTOP - QI2A3RP\SQLEXPRESS; Initial Catalog = Faizol_DB; Integrated Security = True; Encrypt = False