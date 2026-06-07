using Xunit;
using GameStore.Api.Application.DTOs;
using GameStore.Api.Application.Services;
using GameStore.Api.Domain.Entities;
using GameStore.Api.Infrastructure.Repositories;
using NSubstitute;

namespace GameStore.Tests;

public class ProductServiceTests
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _productRepository = Substitute.For<IProductRepository>();
        _categoryRepository = Substitute.For<ICategoryRepository>();
        _service = new ProductService(_productRepository, _categoryRepository);
    }

    [Fact]
    public async Task GetAllAsync_WhenProductsExist_ReturnsProductDtos()
    {
        // Arrange
        var category = new Category { Id = 1, Name = "Games" };
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Elden Ring", Price = 599, CategoryId = 1, Category = category },
            new Product { Id = 2, Name = "Minecraft", Price = 299, CategoryId = 1, Category = category }
        };
        _productRepository.GetAllWithCategoryAsync().Returns(Task.FromResult(products));

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Elden Ring", result[0].Name);
        Assert.Equal("Games", result[0].CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductExists_ReturnsProductDto()
    {
        // Arrange
        var product = new Product
        {
            Id = 1,
            Name = "Gaming Mouse",
            Price = 399,
            CategoryId = 2,
            Category = new Category { Id = 2, Name = "Accessories" }
        };
        _productRepository.GetByIdWithCategoryAsync(1).Returns(Task.FromResult<Product?>(product));

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Gaming Mouse", result!.Name);
        Assert.Equal("Accessories", result.CategoryName);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        // Arrange
        _productRepository.GetByIdWithCategoryAsync(99).Returns(Task.FromResult<Product?>(null));

        // Act
        var result = await _service.GetByIdAsync(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_WhenRequestIsValid_AddsProductAndSaves()
    {
        // Arrange
        var request = new ProductRequestDto { Name = "Keyboard", Price = 799, CategoryId = 1 };
        var category = new Category { Id = 1, Name = "Accessories" };
        _categoryRepository.GetByIdAsync(1).Returns(Task.FromResult<Category?>(category));
        _productRepository.SaveChangesAsync().Returns(Task.FromResult(1));

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        Assert.Equal("Keyboard", result.Name);
        Assert.Equal(799, result.Price);
        await _productRepository.Received(1).AddAsync(Arg.Is<Product>(p => p.Name == "Keyboard" && p.CategoryId == 1));
        await _productRepository.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task CreateAsync_WhenNameIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductRequestDto { Name = "", Price = 100, CategoryId = 1 };

        // Act
        var action = async () => await _service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task CreateAsync_WhenPriceIsZero_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductRequestDto { Name = "Bad Product", Price = 0, CategoryId = 1 };

        // Act
        var action = async () => await _service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task CreateAsync_WhenCategoryDoesNotExist_ThrowsArgumentException()
    {
        // Arrange
        var request = new ProductRequestDto { Name = "Unknown", Price = 100, CategoryId = 99 };
        _categoryRepository.GetByIdAsync(99).Returns(Task.FromResult<Category?>(null));

        // Act
        var action = async () => await _service.CreateAsync(request);

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var request = new ProductRequestDto { Name = "Updated", Price = 250, CategoryId = 1 };
        _categoryRepository.GetByIdAsync(1).Returns(Task.FromResult<Category?>(new Category { Id = 1, Name = "Games" }));
        _productRepository.GetByIdAsync(99).Returns(Task.FromResult<Product?>(null));

        // Act
        var result = await _service.UpdateAsync(99, request);

        // Assert
        Assert.False(result);
        await _productRepository.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_DeletesProductAndSaves()
    {
        // Arrange
        var product = new Product { Id = 1, Name = "Old Game", Price = 99, CategoryId = 1 };
        _productRepository.GetByIdAsync(1).Returns(Task.FromResult<Product?>(product));
        _productRepository.SaveChangesAsync().Returns(Task.FromResult(1));

        // Act
        var result = await _service.DeleteAsync(1);

        // Assert
        Assert.True(result);
        _productRepository.Received(1).Delete(product);
        await _productRepository.Received(1).SaveChangesAsync();
    }
}
