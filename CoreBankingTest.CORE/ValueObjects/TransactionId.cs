using CoreBankingTest.CORE.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoreBankingTest.CORE.ValueObjects
{
    public record TransactionId(Guid Value)
    {
        public static TransactionId Create() => new(Guid.NewGuid());
        public static TransactionId Create(Guid Value) => new(Value);
    }
}
