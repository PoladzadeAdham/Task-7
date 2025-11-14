using ConsoleApp8.Entities;
using ConsoleApp8.Interfaces;

namespace ConsoleApp8
{
    internal class Program
    {
        public delegate bool ProductFilter(string catagory);

        static void Main(string[] args)
        {
            List<IPayment> payments = new List<IPayment>();

            CashPayment cashPayment1 = new CashPayment(2090);
            CashPayment cashPayment2 = new CashPayment(1090);

            CardPayment cardPayment1 = new CardPayment(1350);
            CardPayment cardPayment2 = new CardPayment(1950);

            payments.Add(cashPayment1);
            payments.Add(cashPayment2);
            payments.Add(cardPayment1);
            payments.Add(cardPayment2);

            foreach (IPayment payment in payments)
            {
                payment.Pay(100);
                payment.GetPaymentInfo();
            }


            Console.WriteLine("---------------------------------------------------------");
            //--------------------------------------------------------------------------------------


            Student student1 = new Student(1,"Adham", "Poladzadeh");
            Student student2 = new Student(2,"Davud", "Mammad");
            Student student3 = new Student(3, "Nihat", "Karim");

            InMemoryRepository<Student> inMemory = new InMemoryRepository<Student>();

            inMemory.Add(student1);
            inMemory.Add(student2);
            inMemory.Add(student3);

            var students = inMemory.GetAll();

            inMemory.Delete(3);
            foreach (Student student in students)
            {
                Console.WriteLine($"id: {student.Id}, name: {student.Name}, surname: {student.Surname}");
            }


            Console.WriteLine("---------------------------------------------------------");
            //--------------------------------------------------------------------------------------

            string meatCatagory = "meat";
            string drinkCatagory = "drink";
            string cleanCatagory = "cleany";

            List<Product> products = new List<Product>();
            Product product1 = new Product(1,"sausage", meatCatagory);
            Product product4 = new Product(4,"cow", meatCatagory);
            Product product2 = new Product(2, "sampan", drinkCatagory);
            Product product3 = new Product(3, "vanish", cleanCatagory);

            products.Add(product1);
            products.Add(product2);
            products.Add(product3);
            products.Add(product4);

            //ProductFilter meatFilter = new ProductFilter(X=>X == product1.Catagory);
            //ProductFilter drinkFilter = new ProductFilter(X=>X == product2.Catagory);
            //ProductFilter cleanFilter = new ProductFilter(X=>X == product3.Catagory);

            var res = ProductsFilter(products, x=>x == product1.Catagory);

            foreach (Product product in res)
            {
                Console.WriteLine($"id: {product.Id}, name: {product.Name}, catagory: {product.Catagory}");
            }

        }

        public static List<Product> ProductsFilter(List<Product> products, ProductFilter filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if(filter(product.Catagory))
                {
                    result.Add(product);
                }
            }

            return result;
        }

    }
}
