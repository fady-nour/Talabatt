using Domain.Contracts;
using Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Presistence.Data
{
    public class DataSeeding(StoreDbContext _dbcontext,UserManager<User> _userManager,
        RoleManager<IdentityRole>  _roleManager) : IDataSeeding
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

        public async Task SeedIdentityDataAsync()
        {
            if (!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await _roleManager.RoleExistsAsync("SuperAdmin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            var adminEmail = "Fadynour194@gmail.com";

            var admin = await _userManager.FindByEmailAsync(adminEmail);

            if (admin is null)
            {
                admin = new User
                {
                    DisplayName = "Admin",
                    UserName = adminEmail,
                    Email = adminEmail,
                    PhoneNumber = "01066762584"
                };

                var result = await _userManager.CreateAsync(admin, "P@ssw0rd");

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception(errors);
                }

                await _userManager.AddToRoleAsync(admin, "Admin");
            }

            var superAdminEmail = "Fadynour196@gmail.com";

            var superAdmin = await _userManager.FindByEmailAsync(superAdminEmail);

            if (superAdmin is null)
            {
                superAdmin = new User
                {
                    DisplayName = "SuperAdmin",
                    UserName = superAdminEmail,
                    Email = superAdminEmail,
                    PhoneNumber = "01280859833"
                };

                var result = await _userManager.CreateAsync(superAdmin, "Pa$$w0rd");

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new Exception(errors);
                }

                await _userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
            }
        }

    }
    }

