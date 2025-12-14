using E_Commerce.Web.Controllers.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("{Id}")]
        public ActionResult<Product> GetIDBy(int Id)
        {
            return new Product() { ID = Id };
        }
        [HttpGet]
        public ActionResult<Product> GetAll()
        {
            return new Product() { ID = 100 };
        }

        // POST baseURL/api/product
        [HttpPut]
        public ActionResult<Product> Add(Product product)
        {
            return product;
        }

        // DELETE baseURL/api/product/5
        [HttpDelete]
        public ActionResult<Product> Delete(Product product)
        {
            return product;
        }

        // POST baseURL/api/product
        [HttpPost]
        public ActionResult<Product> Update(Product product)
        {
            return product;
        }

    }
}
