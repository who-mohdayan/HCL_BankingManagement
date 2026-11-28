using System;
using Bankingmanagement_systemusing_Inheritance;

namespace Bankingmanagement_systemusing_Inheritance
{
    internal class savingaccount : bankaccount
    {
        public savingaccount(double balance, string accountno)
            : base(balance, accountno)
        {
        }

        // 1. Override parent instance method
        public override void calculateinterest()
        {
            double interest = balance * 0.06;
            Console.WriteLine("Saving Account Interest: " + interest);
        }

        // 2. Hide parent static method
        public new static void bankpolicy()
        {
            Console.WriteLine("Saving Account Policy: Maintain minimum balance.");
        }

        // 3. Separate child method
        public void accountservicecharge()
        {
            Console.WriteLine("Saving Account Service Charge: 100");
        }
    }
}