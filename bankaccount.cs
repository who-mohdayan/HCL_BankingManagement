using System;
using System.Collections.Generic;
using System.Text;
using Bankingmanagement_systemusing_Inheritance;

namespace Bankingmanagement_systemusing_Inheritance
{
    internal class bankaccount
    {
        protected double balance;
        protected string accountno;
        public bankaccount(double balance, string accountno)
        {
            this.balance = balance;
            this.accountno = accountno;
        }
        //instance method
        public virtual void calculateinterest()
        {
            double interest = balance * 0.04;
            Console.WriteLine("Bank Account Interest: " + interest);

        }
        //instance method
        public static void bankpolicy()
        {
            Console.WriteLine("Bank policy:maintain minimum balance");
        }
        // non-virtual method (c# alternative to final)
        public void accountnumber()
        {
            Console.WriteLine("AccountNumber: " + accountno);
        }
        //private method
        private void calculateservicecharge()
        {
            Console.WriteLine("Bank service charge :100");

        }
        //Access the private method through this public method 
        public void showservicecharge()
        {
            calculateservicecharge();
        }
    }
}



