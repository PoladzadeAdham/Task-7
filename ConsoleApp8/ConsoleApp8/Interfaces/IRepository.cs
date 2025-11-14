namespace ConsoleApp8.Interfaces
{
    public interface IRepository<T>
    {
        public void Add(T entity);
        public bool Delete(int id);
        public List<T> GetAll();

    }
}
