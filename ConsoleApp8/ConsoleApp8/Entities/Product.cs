namespace ConsoleApp8.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Catagory { get; set; }
        public Product()
        {
            
        }

        public Product(int id, string name, string catagory)
        {
            Id = id;
            Name = name;
            Catagory = catagory;            
        }


    }
}
