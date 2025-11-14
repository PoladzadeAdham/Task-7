using ConsoleApp8.Interfaces;

namespace ConsoleApp8.Entities
{
    public class InMemoryRepository<T> : IRepository<T> where T :  Student
    {
        private List<T> list = new List<T>(); 

        public void Add(T entity)
        {
            list.Add(entity);
        }

        public bool Delete(int id)
        {
            T entity = list.Find(x => x.Id == id);

            bool isDeleted = list.Remove(entity);

            if(isDeleted) return true;
            return false;

        }

        public List<T> GetAll()
        {
            return list;
        }
    }
}
