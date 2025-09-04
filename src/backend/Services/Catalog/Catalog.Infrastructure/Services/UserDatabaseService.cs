using Catalog.Domain.Entities;
using Catalog.Domain.Enums;
using Catalog.Infrastructure.Contexts;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Catalog.Infrastructure.Services;

public interface IUserDatabaseService {
    Task<(bool Success, string ConnectionString, string ErrorMessage)> CreateUserDatabaseAsync(Guid userId);
    Task<bool> SeedUserDatabaseAsync(string connectionString, Guid userId);
    Task<bool> DeleteUserDatabaseAsync(Guid userId);
}

public class UserDatabaseService : IUserDatabaseService {
    private readonly ILogger<UserDatabaseService> _logger;
    private readonly string                       _masterConnectionString;

    public UserDatabaseService(ILogger<UserDatabaseService> logger,
                               IConfiguration               configuration
    ) {
        _logger = logger;
        _masterConnectionString = configuration.GetConnectionString("SqlServer")
                                  ?? throw new InvalidOperationException("SqlServer not found");
    }

    public async Task<(bool Success, string ConnectionString, string ErrorMessage)>
        CreateUserDatabaseAsync(Guid userId) {
        var databaseName = $"catalogdb_{userId:N}";

        try {
            // Create database using master connection
            var masterBuilder = new NpgsqlConnectionStringBuilder(_masterConnectionString);
            var masterDbName  = masterBuilder.Database;
            masterBuilder.Database = "postgres"; // Connect to postgres system database

            await using var masterConnection = new NpgsqlConnection(masterBuilder.ToString());
            await masterConnection.OpenAsync();

            // Check if database already exists
            var checkDbCommand = new NpgsqlCommand($"SELECT 1 FROM pg_database WHERE datname = '{databaseName}'",
                                                   masterConnection);
            var exists = await checkDbCommand.ExecuteScalarAsync();
            if (exists != null) {
                _logger.LogWarning("Database {DatabaseName} already exists for user {UserId}", databaseName, userId);

                // Return existing connection string
                var existingBuilder = new NpgsqlConnectionStringBuilder(_masterConnectionString);
                existingBuilder.Database = databaseName;
                return (true, existingBuilder.ToString(), string.Empty);
            }

            // Create new database
            var createDbCommand = new NpgsqlCommand($"CREATE DATABASE \"{databaseName}\"", masterConnection);
            await createDbCommand.ExecuteNonQueryAsync();

            _logger.LogInformation("Database {DatabaseName} created successfully for user {UserId}", databaseName,
                                   userId);

            // Build user-specific connection string
            var userBuilder = new NpgsqlConnectionStringBuilder(_masterConnectionString);
            userBuilder.Database = databaseName;
            var userConnectionString = userBuilder.ToString();

            // Create tables in the new database
            await CreateTablesAsync(userId);

            return (true, userConnectionString, string.Empty);
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to create database for user {UserId}", userId);
            return (false, string.Empty, ex.Message);
        }
    }

    public async Task<bool> SeedUserDatabaseAsync(string connectionString, Guid userId) {
        try {
            var options = new DbContextOptionsBuilder<CatalogDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            await using var context = new CatalogDbContext(userId);

            // Seed categories (same as CatalogSeedData)
            var defaultCategories = new List<Category> {
                                                           new() {
                                                                     Name        = "Electronics",
                                                                     Description = "Electronic devices and gadgets"
                                                                 },
                                                           new() {
                                                                     Name = "Books",
                                                                     Description
                                                                         = "Various kinds of books and literature"
                                                                 },
                                                           new() {
                                                                     Name        = "Clothing",
                                                                     Description = "Apparel and accessories"
                                                                 }
                                                       };

            foreach (var category in defaultCategories) {
                var existingCategory = await context.Categories.AnyAsync(c => c.Name == category.Name);
                if (!existingCategory) {
                    context.Categories.Add(category);
                }
            }

            await context.SaveChangesAsync(); // Use AdminSaveChangesAsync to bypass user context validation

            // Get categories for products
            var categories = await context.Categories.ToListAsync();

            // Seed products (same as CatalogSeedData)
            var defaultProducts = new List<Product> {
                                                        new() {
                                                                  Name = "Smartphone",
                                                                  CategoryId = categories
                                                                      .FirstOrDefault(c => c.Name == "Electronics")?.Id,
                                                                  Description
                                                                      = "Latest model smartphone with advanced features",
                                                                  BasePrice = 699.99M,
                                                                  Barcode   = "1234567890123",
                                                                  Brand     = "TechBrand",
                                                                  Type = new ProductStatus {
                                                                             VariantType = VariantTypeEnum.Color,
                                                                             Value       = "Black"
                                                                         }
                                                              },
                                                        new() {
                                                                  Name = "Novel Book",
                                                                  CategoryId = categories
                                                                      .FirstOrDefault(c => c.Name == "Books")?.Id,
                                                                  Description
                                                                      = "Bestselling novel by a renowned author",
                                                                  BasePrice = 19.99M,
                                                                  Barcode   = "9876543210987",
                                                                  Brand     = "BookPublisher",
                                                                  Type = new ProductStatus {
                                                                             VariantType = VariantTypeEnum.Material,
                                                                             Value       = "Paperback"
                                                                         }
                                                              },
                                                        new() {
                                                                  Name = "T-Shirt",
                                                                  CategoryId = categories
                                                                      .FirstOrDefault(c => c.Name == "Clothing")?.Id,
                                                                  Description
                                                                      = "Comfortable cotton t-shirt in various sizes",
                                                                  BasePrice = 14.99M,
                                                                  Barcode   = "5556667778888",
                                                                  Brand     = "FashionBrand",
                                                                  Type = new ProductStatus {
                                                                             VariantType = VariantTypeEnum.Size,
                                                                             Value       = "Medium"
                                                                         }
                                                              }
                                                    };

            foreach (var product in defaultProducts) {
                var existingProduct = await context.Products.AnyAsync(p => p.Name == product.Name);
                if (!existingProduct) {
                    context.Products.Add(product);
                }
            }

            await context.SaveChangesAsync();

            _logger.LogInformation("Successfully seeded database for user {UserId}", userId);
            return true;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to seed database for user {UserId}", userId);
            return false;
        }
    }

    private async Task CreateTablesAsync(Guid userId) {
        await using var context = new CatalogDbContext(userId);
        await context.Database.EnsureCreatedAsync();

        _logger.LogInformation("Tables created successfully in user database");
    }

    public async Task<bool> DeleteUserDatabaseAsync(Guid userId) {
        var databaseName = $"catalogdb_{userId:N}";

        try {
            // Connect to postgres system database to drop user database
            var masterBuilder = new NpgsqlConnectionStringBuilder(_masterConnectionString);
            masterBuilder.Database = "postgres";

            await using var masterConnection = new NpgsqlConnection(masterBuilder.ToString());
            await masterConnection.OpenAsync();

            // Check if database exists
            var checkDbCommand = new NpgsqlCommand($"SELECT 1 FROM pg_database WHERE datname = '{databaseName}'",
                                                   masterConnection);
            var exists = await checkDbCommand.ExecuteScalarAsync();

            if (exists == null) {
                _logger.LogWarning("Database {DatabaseName} does not exist for user {UserId}", databaseName, userId);
                return true;
            }

            // Terminate all connections to the database before dropping
            var terminateConnectionsCommand = new NpgsqlCommand(
                                                                $"SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = '{databaseName}' AND pid <> pg_backend_pid()",
                                                                masterConnection);
            await terminateConnectionsCommand.ExecuteNonQueryAsync();

            // Drop the database
            var dropDbCommand = new NpgsqlCommand($"DROP DATABASE \"{databaseName}\"", masterConnection);
            await dropDbCommand.ExecuteNonQueryAsync();

            _logger.LogInformation("Database {DatabaseName} deleted successfully for user {UserId}", databaseName,
                                   userId);
            return true;
        }
        catch (Exception ex) {
            _logger.LogError(ex, "Failed to delete database for user {UserId}", userId);
            return false;
        }
    }
}