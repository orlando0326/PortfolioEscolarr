using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEscolar.Api.Data;
using PortfolioEscolar.Api.Models;
using PortfolioEscolar.Api.Models.DTOs;

namespace PortfolioEscolar.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProfessoresController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProfessoresController(AppDbContext context)
    {
        _context = context;
    }

    // POST - Cadastrar professor
    [HttpPost]
    public async Task<IActionResult> CriarProfessor(SalvarProfessorDTO dto)
    {
        if (await _context.Professores.AnyAsync(p => p.Email == dto.Email))
            return Conflict("Já existe um professor com esse e-mail.");

        var professor = new Professor
        {
            Nome = dto.Nome,
            Email = dto.Email
        };

        _context.Professores.Add(professor);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterProfessor), new { id = professor.Id },
            new ResumoProfessorDTO
            {
                Id = professor.Id,
                Nome = professor.Nome,
                Email = professor.Email,
                QuantidadeTurmas = 0
            });
    }

    // GET - Listar professores
    [HttpGet]
    public async Task<IActionResult> ObterProfessores()
    {
        var professores = await _context.Professores
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .Select(p => new ResumoProfessorDTO
            {
                Id = p.Id,
                Nome = p.Nome,
                Email = p.Email,
                QuantidadeTurmas = p.Turmas.Count
            })
            .ToListAsync();

        return Ok(professores);
    }

    // GET - Professor com as turmas dele
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterProfessor(int id)
    {
        var professor = await _context.Professores
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ProfessorDetalheDTO
            {
                Id = p.Id,
                Nome = p.Nome,
                Email = p.Email,
                Turmas = p.Turmas.Select(t => new TurmaNoProfessorDTO
                {
                    Id = t.Id,
                    Nome = t.Nome,
                    Ano = t.Ano
                }).ToList()
            })
            .FirstOrDefaultAsync();

        if (professor == null)
            return NotFound("Professor não encontrado.");

        return Ok(professor);
    }

    // PUT - Editar professor
    [HttpPut("{id}")]
    public async Task<IActionResult> EditarProfessor(int id, SalvarProfessorDTO dto)
    {
        var professor = await _context.Professores.FirstOrDefaultAsync(p => p.Id == id);

        if (professor == null)
            return NotFound("Professor não encontrado.");

        if (await _context.Professores.AnyAsync(p => p.Email == dto.Email && p.Id != id))
            return Conflict("Já existe um professor com esse e-mail.");

        professor.Nome = dto.Nome;
        professor.Email = dto.Email;

        await _context.SaveChangesAsync();

        return Ok("Professor atualizado com sucesso!");
    }

    // DELETE - Excluir professor
    [HttpDelete("{id}")]
    public async Task<IActionResult> ExcluirProfessor(int id)
    {
        var professor = await _context.Professores.FirstOrDefaultAsync(p => p.Id == id);

        if (professor == null)
            return NotFound("Professor não encontrado.");

        if (await _context.Turmas.AnyAsync(t => t.ProfessorId == id))
            return Conflict("Não é possível excluir: o professor ainda tem turmas vinculadas.");

        _context.Professores.Remove(professor);
        await _context.SaveChangesAsync();

        return Ok("Professor excluído com sucesso!");
    }
}
