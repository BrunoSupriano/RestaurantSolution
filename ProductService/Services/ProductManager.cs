using ProductService.Models;
using ProductService.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProductService.Services
{
    public interface IProductManager
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }

    public class ProductManager : IProductManager
    {
        private readonly IProductRepository _repository;

        public ProductManager(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetAllAsync() => await _repository.GetAllAsync();
        public async Task<Product?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);
        public async Task<Product> CreateAsync(Product product) => await _repository.AddAsync(product);
        public async Task UpdateAsync(Product product) => await _repository.UpdateAsync(product);
        public async Task DeleteAsync(int id) => await _repository.DeleteAsync(id);
    }
}