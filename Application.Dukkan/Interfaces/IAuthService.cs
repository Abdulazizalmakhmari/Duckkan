using System;
using System.Collections.Generic;
using System.Text;
using Application.Dukkan.DTOS;

namespace Application.Dukkan.Interfaces;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterDto dto);

    Task<AuthResultDto> LoginAsync(LoginDto dto);
}