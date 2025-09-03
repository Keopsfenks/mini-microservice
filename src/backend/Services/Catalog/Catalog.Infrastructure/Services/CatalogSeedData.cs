using Catalog.Application.Repositories;
using Catalog.Domain.Database;
using Catalog.Domain.Entities;
using Catalog.Domain.Enums;
using Catalog.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Catalog.Infrastructure.Services;

public interface ICatalogSeedData {
    Task SeedAsync();
}

public sealed class CatalogSeedData : ICatalogSeedData {
    private readonly ILogger<CatalogSeedData>     _logger;
    private readonly ICatalogRepository<Category> _categoryRepository;
    private readonly IUnitOfWork                  _database;
    private readonly CatalogDbContext             _catalogDbContext;
    private readonly ICatalogRepository<Product>  _productRepository;

    public CatalogSeedData(ILogger<CatalogSeedData>     logger,
                           ICatalogRepository<Category> categoryRepository,
                           ICatalogRepository<Product>  productRepository,
                           IUnitOfWork                  database,
                           CatalogDbContext             catalogDbContext
    ) {
        _logger             = logger;
        _categoryRepository = categoryRepository;
        _productRepository  = productRepository;
        _database           = database;
        _catalogDbContext   = catalogDbContext;
    }

    public async Task SeedAsync() {
        await SeedCategoryAsync();
        await SeedProductAsync();
    }

    private async Task SeedCategoryAsync() {
        var defaultCategories = new List<Category> {
                                                       new() {
                                                                 Name        = "Electronics",
                                                                 Description = "Electronic devices and gadgets"
                                                             },
                                                       new() {
                                                                 Name        = "Books",
                                                                 Description = "Various kinds of books and literature"
                                                             },
                                                       new() {
                                                                 Name        = "Clothing",
                                                                 Description = "Apparel and accessories"
                                                             }
                                                   };

        foreach (var category in defaultCategories) {
            var existingCategory = await _categoryRepository.AnyAsync(c => c.Name == category.Name);

            if (!existingCategory) {
                var result = await _categoryRepository.AddAsync(category);

                if (result.State != EntityState.Added) {
                    _logger.LogError("Failed to create category '{CategoryName}'", category.Name);
                    continue;
                }

                _logger.LogInformation("Category '{CategoryName}' created successfully", category.Name);
            }
        }

        await _database.SaveChangesAsync();
    }

    private async Task SeedProductAsync() {
        var categories = await _categoryRepository.GetAll().ToListAsync();
        var defaultProducts = new List<Product> {
                                                    new Product() {
                                                                      Name = "Smartphone",
                                                                      CategoryId = categories
                                                                          .FirstOrDefault(c => c.Name == "Electronics")
                                                                          ?.Id,
                                                                      Description
                                                                          = "Latest model smartphone with advanced features",
                                                                      BasePrice = 699.99M,
                                                                      Barcode   = "1234567890123",
                                                                      Brand     = "TechBrand",
                                                                      Type = new ProductStatus() {
                                                                                 VariantType
                                                                                     = VariantTypeEnum.Color,
                                                                                 Value = "Black"
                                                                             }
                                                                  },
                                                    new Product() {
                                                                      Name = "Novel Book",
                                                                      CategoryId = categories
                                                                          .FirstOrDefault(c => c.Name == "Books")
                                                                          ?.Id,
                                                                      Description
                                                                          = "Bestselling novel by a renowned author",
                                                                      BasePrice = 19.99M,
                                                                      Barcode   = "9876543210987",
                                                                      Brand     = "BookPublisher",
                                                                      Type = new ProductStatus() {
                                                                                 VariantType
                                                                                     = VariantTypeEnum.Material,
                                                                                 Value = "Paperback"
                                                                             }
                                                                  },
                                                    new Product() {
                                                                      Name = "T-Shirt",
                                                                      CategoryId = categories
                                                                          .FirstOrDefault(c => c.Name == "Clothing")
                                                                          ?.Id,
                                                                      Description
                                                                          = "Comfortable cotton t-shirt in various sizes",
                                                                      BasePrice = 14.99M,
                                                                      Barcode   = "5556667778888",
                                                                      Brand     = "FashionBrand",
                                                                      Type = new ProductStatus() {
                                                                                 VariantType
                                                                                     = VariantTypeEnum.Size,
                                                                                 Value = "Medium"
                                                                             }
                                                                  }
                                                };
        foreach (var product in defaultProducts) {
            var existingProduct = await _productRepository.AnyAsync(p => p.Name == product.Name);
            if (!existingProduct) {
                var result = await _productRepository.AddAsync(product);

                if (result.State != EntityState.Added) {
                    _logger.LogError("Failed to create product '{ProductName}'", product.Name);
                    continue;
                }

                _logger.LogInformation("Product '{ProductName}' created successfully", product.Name);
            }
        }

        await _database.SaveChangesAsync();
    }
}