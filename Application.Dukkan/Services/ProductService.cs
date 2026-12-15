using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;
using Application.Dukkan.Interfaces;
using Application.Dukkan.Mappings;
using Domain.Dukkan.Modeles.ProductModeles;

namespace Application.Dukkan.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _products;

    public ProductService(IProductRepository products)
    {
        _products = products;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync()
    {
        var list = await _products.GetAllAsync();

        return list.Select(p => p.ToDto()).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _products.GetByIdAsync(id);

        return product?.ToDto();
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Products
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.StockQuantity,
            CategoryId = dto.CategoryId
        };

        await _products.AddAsync(product);
        await _products.SaveChangesAsync();

        var saved = await _products.GetByIdAsync(product.Id);

        return saved!.ToDto();
    }

    public async Task<bool> UpdateAsync(
        int id, UpdateProductDto dto)
    {
        var product = await _products.GetByIdAsync(id);

        if (product is null)
            return false;

        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.StockQuantity;
        product.CategoryId = dto.CategoryId;

        _products.Update(product);

        await _products.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _products.GetByIdAsync(id);

        if (product is null)
            return false;

        _products.Delete(product);

        await _products.SaveChangesAsync();

        return true;
    }
}