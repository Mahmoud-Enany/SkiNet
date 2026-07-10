using core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace core.interfaces
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetProductsAsync(string? type , string? brand,string? sort);
        Task<Product?> GetProductByIdAsync(int id);

        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(Product product);
        bool ProductExists(int id);
        Task<bool> SaveChangesAsync();

        Task<IReadOnlyList<string>> GetTypesAsync();
        Task<IReadOnlyList<string>> GetBrandsAsync();

    }
}
