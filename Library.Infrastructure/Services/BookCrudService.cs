using Library.Infrastructure.Models;
using Library.Infrastructure.Repositories;

namespace Library.Infrastructure.Services
{
    public class BookCrudService
    {
        private readonly IRepository<BookModel> _repository;

        public BookCrudService(IRepository<BookModel> repository)
        {
            _repository = repository;
        }

        public async Task<bool> CreateAsync(BookModel element)
        {
            await _repository.AddAsync(element);
            return true;
        }

        public async Task<IEnumerable<BookModel>> ReadAllAsync()
        {
            return await _repository.GetAllAsync();
        }
        
        [cite_start]// Інші методи ReadAsync, UpdateAsync, RemoveAsync реалізуються аналогічно [cite: 79-84]
    }
}