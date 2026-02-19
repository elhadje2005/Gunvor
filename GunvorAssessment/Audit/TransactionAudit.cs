using GunvorAssessment.Account;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GunvorAssessment.Audit
{
    public class TransactionAudit : ITransactionAudit
    {
        public List<Transaction> transactions;

        public Task<IEnumerable<Transaction>> GetAccountTransactionsAsync(int accountNumber)
        {
            var res =  Task.Run(() =>
            {
                this.transactions;
            });
        }

        public Task WriteTransactionAsync(Transaction transaction)
        {
            Task.Run(() =>
            {
                transaction.add(transaction);
            });
        }
    }
}
