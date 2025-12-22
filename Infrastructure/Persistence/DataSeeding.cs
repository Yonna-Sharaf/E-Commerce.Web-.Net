using DomainLayer.Contracts;
using E_Commerce.Web.DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.Contexts;
using System.Text.Json;

namespace Persistence
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext _dbContext;

        public DataSeeding(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task DataSeedAsync()
        {
            try
            {
                if ((await _dbContext.Database.GetPendingMigrationsAsync()).Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                if (!await _dbContext.ProductBrands.AnyAsync())
                {
                    //var productBrandsData =
                    //    await File.ReadAllTextAsync(@"..\Infrastructure\Persistence\Data\DataSeed\brands.json");
                    
                    var productBrandsData =
                         File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeed\brands.json");

                    var productBrands =
                        JsonSerializer.Deserialize<List<ProductBrand>>(productBrandsData);

                    if (productBrands?.Any() == true)
                    {
                        await _dbContext.ProductBrands.AddRangeAsync(productBrands);
                    }
                }

                if (!await _dbContext.ProductTypes.AnyAsync())
                {
                    var productTypesData =
                         File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeed\types.json");

                    var productTypes =
                        JsonSerializer.Deserialize<List<ProductType>>(productTypesData);

                    if (productTypes?.Any() == true)
                    {
                        await _dbContext.ProductTypes.AddRangeAsync(productTypes);
                    }
                }

                if (!await _dbContext.Products.AnyAsync())
                {
                    var productsData =
                         File.OpenRead(@"..\Infrastructure\Persistence\Data\DataSeed\products.json");

                    var products =
                        JsonSerializer.Deserialize<List<Product>>(productsData);

                    if (products?.Any() == true)
                    {
                        await _dbContext.Products.AddRangeAsync(products);
                    }
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
