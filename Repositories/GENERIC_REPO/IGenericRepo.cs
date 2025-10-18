namespace SchoolDemo.Repositories.GENERIC_REPO
{
    public interface IGenericRepo<T> where T : class
    {
        Task Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<T> Get(int id);
        Task<List<T>> GetAll();
    }
}
