using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.InterfaceMoq
{
    // ProductService dépend de IProductRepository
    public class ProductService
    {
        private readonly IProductRepository _repository;
        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }
        public string GetProductName(int id)
        {
            var product = _repository.GetProductById(id);
            return product?.Name ?? "Unknown";
        }
    }
}
