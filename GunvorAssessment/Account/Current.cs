using GunvorAssessment.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GunvorAssessment.Account
{
    public class Current : IAccount
    {
        public int AccountNumber { get; }
        /// <summary>
        /// This should be a negative number when different from zero
        /// </summary>
        public decimal OverdraftLimit { get; set; }
        public decimal Balance { get; set; }

        public Task DepositAsync(decimal amount)
        {
            var res = Task.Run(() =>
            {
                if (amount >= 0)
                    Balance += amount;
            });
            return res;
        }

        public Task WithdrawAsync(decimal amount)
        {
            var res = Task.Run(() =>
            {
                if (amount >= 0 && Balance >= amount)
                    Balance -= amount;
            });
            return res;
        }
    }
}
