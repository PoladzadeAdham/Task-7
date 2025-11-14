using ConsoleApp8.Interfaces;

namespace ConsoleApp8.Entities
{
    public class CardPayment : IPayment
    {
        private double cardBalance;

        public CardPayment(double CardBalance)
        {
            cardBalance = CardBalance;
        }

        public void GetPaymentInfo()
        {
            Console.WriteLine($"Kartdaki balansiniz: {cardBalance}");
        }

        public void Pay(double amount)
        {
            if(amount == null || amount <= 0)
            {
                Console.WriteLine("Muvafiq miqdari daxil edin: ");
                return;
            }

            cardBalance -= amount;
        }
    }
}
