using CoreBankingTest.CORE.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBankingTest.CORE.ValueObjects
{
    public record CustomerId(Guid Value)
    {
        public static CustomerId Create() => new(Guid.NewGuid());
        public static CustomerId Create(Guid Value)=> new(Value);
    }
}