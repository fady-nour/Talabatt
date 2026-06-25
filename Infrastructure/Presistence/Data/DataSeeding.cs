using Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence.Data
{
    public class DataSeeding(StoreDbContext _dbcontext) : IDataSeeding
    {
        public async Task SeedDataAsync()
        {

            try
            {
                if ((await _dbcontext.Database.GetPendingMigrationsAsync()).Any())
                {
                    await _dbcontext.Database.MigrateAsync();
                }
                if (!_dbcontext.ProductBrands.Any())
                {
                    var ProductBrandData = File.OpenRead("..\\Infrastructure\\Presistence\\Data\\DataSeed\\brands.json");
                    var ProductBrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(ProductBrandData);
                    if (ProductBrands is not null && ProductBrands.Any())
                        await _dbcontext.ProductBrands.AddRangeAsync(ProductBrands);
                }
                if (!_dbcontext.ProductTypes.Any())
                {
                    var ProductTypeData = File.OpenRead("..\\Infrastructure\\Presistence\\Data\\DataSeed\\types.json");
                    var ProductType = await JsonSerializer.DeserializeAsync<List<ProductType>>(ProductTypeData);
                    if (ProductType is not null && ProductType.Any())
                      await  _dbcontext.ProductTypes.AddRangeAsync(ProductType);
                }
                if (!_dbcontext.Products.Any())
                {
                    var ProductData = File.OpenRead("..\\Infrastructure\\Presistence\\Data\\DataSeed\\products.json");
                    var product = await JsonSerializer.DeserializeAsync<List<Product>>(ProductData);
                    if (product is not null && product.Any())
                        await _dbcontext.Products.AddRangeAsync(product);
                }
                await _dbcontext.SaveChangesAsync();
            }
            catch (Exception ex)
            {

              
            }
           
        }
    }
}
