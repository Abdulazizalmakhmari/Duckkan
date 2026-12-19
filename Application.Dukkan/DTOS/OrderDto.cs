using System;
using System.Collections.Generic;
using System.Text;
namespace Application.Dukkan.DTOS;

public record OrderDto(
    int Id,
    DateTime OrderDate,
    string Status,
    decimal TotalAmount
);