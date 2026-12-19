using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Application.Dukkan.DTOS;

public record ProductDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    int StockQuantity,
    string CategoryName
);

public record CreateProductDto(
    [Required, MaxLength(200)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    decimal Price,
    [Range(0, int.MaxValue)] int StockQuantity,
    [Range(1, int.MaxValue)] int CategoryId
);

public record UpdateProductDto(
    [Required, MaxLength(200)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    decimal Price,
    [Range(0, int.MaxValue)] int StockQuantity,
    [Range(1, int.MaxValue)] int CategoryId
);