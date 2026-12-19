using System;
using System.Collections.Generic;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.Dukkan.Common;
using Application.Dukkan.DTOS;
using Application.Dukkan.Interfaces;
using Domain.Dukkan.Modeles.Users;
using Infastructure.Dukkan.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Infastructure.Dukkan.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _users;
    private readonly ApplicationDbContext _context;
    private readonly JwtSettings _jwt;

    public AuthService(
        UserManager<AppUser> users,
        ApplicationDbContext context,
        JwtSettings jwt)
    {
        _users = users;
        _context = context;
        _jwt = jwt;
    }

    public async Task<AuthResultDto> RegisterAsync(
        RegisterDto dto)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        if (await _context.Customers.AnyAsync(
            c => c.Email == dto.Email))
        {
            return new AuthResultDto(
                false, null,
                new[] { "Registration could not be completed." });
        }

        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email
        };

        var result = await _users.CreateAsync(
            user, dto.Password);

        if (!result.Succeeded)
        {
            return new AuthResultDto(
                false,
                null,
                result.Errors.Select(e => e.Description));
        }

        var roleResult = await _users.AddToRoleAsync(
            user, "Customer");

        if (!roleResult.Succeeded)
        {
            return new AuthResultDto(
                false,
                null,
                roleResult.Errors.Select(e => e.Description));
        }

        _context.Customers.Add(new Customer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            UserId = user.Id
        });

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return await LoginAsync(
            new LoginDto(dto.Email, dto.Password));
    }

    public async Task<AuthResultDto> LoginAsync(
        LoginDto dto)
    {
        var user = await _users.FindByEmailAsync(dto.Email);

        if (user is null ||
            await _users.IsLockedOutAsync(user))
        {
            return new AuthResultDto(
                false, null,
                new[] { "Wrong email or password" });
        }

        if (!await _users.CheckPasswordAsync(
            user, dto.Password))
        {
            await _users.AccessFailedAsync(user);

            return new AuthResultDto(
                false, null,
                new[] { "Wrong email or password" });
        }

        await _users.ResetAccessFailedCountAsync(user);

        var roles = await _users.GetRolesAsync(user);

        var token = CreateToken(user, roles);

        return new AuthResultDto(
            true, token, Array.Empty<string>());
    }

    private string CreateToken(
        AppUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

        claims.AddRange(
            roles.Select(r =>
                new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwt.Key));

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _jwt.ExpiryMinutes),
            signingCredentials: new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler()
            .WriteToken(token);
    }
}