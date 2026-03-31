namespace EF_Practice.Repository
{
    public interface IRepository<T, TPkey> where T : class 
    {
        IEnumerable<T>? GetAll();
        T? Get(TPkey id);
        bool Add(T data);
        bool Update(TPkey id, T data);
        bool Delete(TPkey id);
    }
}
