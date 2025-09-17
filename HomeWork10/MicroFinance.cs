using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeWork10
{
    public class MicroFinance : FinanceOperations
    {
        public double CalculateLoanPercent(int month, double AmountPerMonth)
        {
            return (month * AmountPerMonth * 0.1) + (month * 4);
        }

        public bool CheckUserHistory()
        {
           return true;

        }
    }
}
