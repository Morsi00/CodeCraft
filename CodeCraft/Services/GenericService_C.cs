using CodeCraft.Repositories;

namespace CodeCraft.Services
{
    public class GenericService_C<T> : GenericService_I<T> where T : class
    {

        private GenericRepository_I<T> _repository;
        

        public GenericService_C(GenericRepository_I<T> repository)
        {
            _repository = repository;

        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _repository.AddAsync(entity);
            await _repository.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            _repository.Update(entity);
        }

        public void Delete(T entity)
        {
            _repository.Delete(entity);
        }

        public async Task SaveChangesAsync()
        {
            await _repository.SaveChangesAsync();
        }

    }
}
