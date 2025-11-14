using ConsoleApp8.Interfaces;

namespace ConsoleApp8.Entities
{
    public class CashPayment : IPayment
    {
        private double balance;

        public CashPayment(double balance)
        {
            this.balance = balance;
        }

        public void GetPaymentInfo()
        {
            Console.WriteLine($"Balansiniz: {balance}");
        }

        public void Pay(double amount)
        {
            if (amount == null || amount <= 0)
            {
                Console.WriteLine("Muvafiq miqdari daxil edin: ");
                return;
            }

            balance -= amount;
        }
    }
}
