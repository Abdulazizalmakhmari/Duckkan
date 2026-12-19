using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;
using Application.Dukkan.Interfaces;
using Application.Dukkan.Mappings;
using Domain.Dukkan.Modeles.ProductModeles;

namespace Application.Dukkan.Services;

public class CategoryService : ICategoryService
{
    private readonly IGenericRepository<Category> _categories;

    public CategoryService(IGenericRepository<Category> categories)
    {
        _categories = categories;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync()
    {
        var list = await _categories.GetAllAsync();

        return list.Select(c => c.ToDto()).ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _categories.GetByIdAsync(id);

        return category?.ToDto();
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description
        };

        await _categories.AddAsync(category);
        await _categories.SaveChangesAsync();

        return category.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _categories.GetByIdAsync(id);

        if (category is null)
            return false;

        category.Name = dto.Name;
        category.Description = dto.Description;

        _categories.Update(category);
        await _categories.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _categories.GetByIdAsync(id);

        if (category is null)
            return false;

        _categories.Delete(category);
        await _categories.SaveChangesAsync();

        return true;
    }
}