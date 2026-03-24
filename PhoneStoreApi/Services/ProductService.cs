namespace PhoneStoreApi.Services;

using PhoneStoreApi.DTOs.Product;
using PhoneStoreApi.Models;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task<Product> CreateAsync(CreateProductDto dto);
    Task<bool> UpdateAsync(UpdateProductDto dto);
    Task<bool> DeleteAsync(int id);
}
