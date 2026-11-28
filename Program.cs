using System;

namespace Bankingmanagement_systemusing_Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bankaccount account = new bankaccount(10000, "BA101");

            savingaccount savings = new savingaccount(2000, "SA202");

            // 1. Parent instance method
            Console.WriteLine("1. BankAccount Interest");
            account.calculateinterest();

            // 2. Parent static method
            Console.WriteLine("\n2. BankAccount Policy");
            bankaccount.bankpolicy();

            // 3. Parent account number method
            Console.WriteLine("\n3. Bank Account Number");
            account.accountnumber();

            // 4. Parent private method through public wrapper
            Console.WriteLine("\n4. Bank Account Service Charge");
            account.showservicecharge();

            // 5. Child overridden instance method
            Console.WriteLine("\n5. Saving Account Interest");
            savings.calculateinterest();

            // 6. Child static method
            Console.WriteLine("\n6. Saving Account Policy");
            savingaccount.bankpolicy();

            // 7. Inherited account number method
            Console.WriteLine("\n7. Savings Account Number");
            savings.accountnumber();

            // 8. Child's separate service charge method
            Console.WriteLine("\n8. Savings Service Charge");
            savings.accountservicecharge();

            // 9. Parent private method through public wrapper
            Console.WriteLine("\n9. Parent Service Charge");
            savings.showservicecharge();

            // 10. Runtime polymorphism
            Console.WriteLine("\n10. Runtime Polymorphism");
            bankaccount reference = savings;
            reference.calculateinterest();

            Console.ReadLine();
        }
    }
}