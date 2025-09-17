using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork10
{
    internal class Bank : FinanceOperations
    {
        public double CalculateLoanPercent(int month, double AmountPerMonth)
        {
            return month * AmountPerMonth * 0.05;
        }

        public bool CheckUserHistory()
        {
            var random = new Random();
            return random.Next(0, 2) == 1;
        }
    }
}
