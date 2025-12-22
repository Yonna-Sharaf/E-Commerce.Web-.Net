using Shared.DataTransferObject;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface IProductService
    {
        // Retrieves all products asynchronously.
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        // Retrieves a product by its unique identifier asynchronously.
        Task<ProductDto?> GetProductByIdAsync(int id); 
        Task<IEnumerable<BrandDto>> GetAllBrandsAsync();
        Task<IEnumerable<TypeDto>> GetAllTypesAsync();
    }
}
