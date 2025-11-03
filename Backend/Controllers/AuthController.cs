using Backend.Application.DTOs;
using Backend.Application.Interfaces;
using Backend.Core.Entities;
using Backend.Core.Interfaces;
using Backend.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : BaseController
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtService _jwtService;

    public AuthController(ApplicationDbContext context, IJwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        if (await _context.Set<Usuario>().AnyAsync(u => u.Email == registerDto.Email))
            return BadRequest("Email já está em uso");

        var usuario = new Usuario
        {
            Nome = registerDto.Nome,
            Email = registerDto.Email,
            PasswordHash = HashPassword(registerDto.Password),
            Role = "User"
        };

        await _context.Set<Usuario>().AddAsync(usuario);
        await _context.SaveChangesAsync();

        var token = _jwtService.GenerateToken(usuario.Email, usuario.Nome, usuario.Role);
        var refreshToken = _jwtService.GenerateRefreshToken();

        usuario.RefreshToken = refreshToken;
        usuario.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _context.SaveChangesAsync();

        return Ok(new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            Email = usuario.Email,
            Nome = usuario.Nome
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var usuario = await _context.Set<Usuario>()
            .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

        if (usuario == null || !VerifyPassword(loginDto.Password, usuario.PasswordHash))
            return Unauthorized("Email ou senha inválidos");

        var token = _jwtService.GenerateToken(usuario.Email, usuario.Nome, usuario.Role);
        var refreshToken = _jwtService.GenerateRefreshToken();

        usuario.RefreshToken = refreshToken;
        usuario.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _context.SaveChangesAsync();

        return Ok(new AuthResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddMinutes(60),
            Email = usuario.Email,
            Nome = usuario.Nome
        });
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }

    private bool VerifyPassword(string password, string hash)
    {
        var hashOfInput = HashPassword(password);
        return hashOfInput == hash;
    }
}

