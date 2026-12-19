using System;
using System.Collections.Generic;
using System.Text;
namespace Application.Dukkan.DTOS;

public record CustomerDto(
    int Id,
    string FullName,
    string Email,
    string? Phone,
    string? Address
);