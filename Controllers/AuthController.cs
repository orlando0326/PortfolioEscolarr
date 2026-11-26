using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEscolar.Api.Data;
using PortfolioEscolar.Api.Models;
using PortfolioEscolar.Api.Models.DTOs;

namespace PortfolioEscolar.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<Usuario> _hasher = new();

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    // POST - Registrar usuário
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDTO dto)
    {
        if (await _context.Usuarios.AnyAsync(u => u.Username == dto.Username))
            return Conflict("Esse nome de usuário já está em uso.");

        var novoUsuario = new Usuario
        {
            Nome = dto.Nome,
            Username = dto.Username,
            CreatedAt = DateTime.Now
        };

        // A senha nunca é salva em texto puro: só o hash
        novoUsuario.PasswordHash = _hasher.HashPassword(novoUsuario, dto.Password);

        _context.Usuarios.Add(novoUsuario);
        await _context.SaveChangesAsync();

        return Ok("Usuário registrado com sucesso!");
    }

    // POST - Login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (usuario == null)
            return Unauthorized("Credenciais inválidas.");

        var resultado = _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, dto.Password);

        if (resultado == PasswordVerificationResult.Failed)
            return Unauthorized("Credenciais inválidas.");

        return Ok(new { message = "Login realizado com sucesso!", userId = usuario.Id, nome = usuario.Nome });
    }
}
