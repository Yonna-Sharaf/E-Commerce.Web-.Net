using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DataTransferObject;


namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // baseUrl/api/products
 public class ProductsController(IServiceManager _serviceManager) : ControllerBase
    {
        //Get all products
        //Get Product by Id 
        //Get all brands
        //Get all types

        [HttpGet]
        //Get:baseUrl/api/Products
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetAllProducts()
        {
            var products = await _serviceManager.ProductService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        //Get:baseUrl/api/Products/5
        public async Task<ActionResult<ProductDto>> GetProductById(int id)
        {
            var product = await _serviceManager.ProductService.GetProductByIdAsync(id);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpGet("brands")]
        //Get:baseUrl/api/Products/brand
        public async Task<ActionResult<IEnumerable<BrandDto>>> GetAllBrands()
        {
            var brands = await _serviceManager.ProductService.GetAllBrandsAsync();
            return Ok(brands);
        }

        [HttpGet("Types")]
        //Get:baseUrl/api/Products/Types
        public async Task<ActionResult<IEnumerable<TypeDto>>> GetAllTypes()
        {
            var Types = await _serviceManager.ProductService.GetAllTypesAsync();
            return Ok(Types);
        }

    } 
}
