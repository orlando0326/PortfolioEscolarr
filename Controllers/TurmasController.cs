using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEscolar.Api.Data;
using PortfolioEscolar.Api.Models;
using PortfolioEscolar.Api.Models.DTOs;

namespace PortfolioEscolar.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TurmasController : ControllerBase
{
    private readonly AppDbContext _context;

    public TurmasController(AppDbContext context)
    {
        _context = context;
    }

    // POST - Criar turma
    [HttpPost]
    public async Task<IActionResult> CriarTurma(SalvarTurmaDTO dto)
    {
        var professor = await _context.Professores
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == dto.ProfessorId);

        if (professor == null)
            return BadRequest("Professor não encontrado.");

        var turma = new Turma
        {
            Nome = dto.Nome,
            Ano = dto.Ano,
            ProfessorId = dto.ProfessorId
        };

        _context.Turmas.Add(turma);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterTurma), new { id = turma.Id },
            new ResumoTurmaDTO
            {
                Id = turma.Id,
                Nome = turma.Nome,
                Ano = turma.Ano,
                ProfessorId = professor.Id,
                ProfessorNome = professor.Nome,
                QuantidadeAlunos = 0
            });
    }

    // GET - Listar turmas (opcional: ?professorId=1)
    [HttpGet]
    public async Task<IActionResult> ObterTurmas([FromQuery] int? professorId)
    {
        var consulta = _context.Turmas.AsNoTracking();

        if (professorId.HasValue)
            consulta = consulta.Where(t => t.ProfessorId == professorId.Value);

        var turmas = await consulta
            .OrderBy(t => t.Nome)
            .Select(t => new ResumoTurmaDTO
            {
                Id = t.Id,
                Nome = t.Nome,
                Ano = t.Ano,
                ProfessorId = t.ProfessorId,
                ProfessorNome = t.Professor!.Nome,
                QuantidadeAlunos = t.Alunos.Count
            })
            .ToListAsync();

        return Ok(turmas);
    }

    // GET - Turma com os alunos dela
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterTurma(int id)
    {
        var turma = await _context.Turmas
            .AsNoTracking()
            .Where(t => t.Id == id)
            .Select(t => new TurmaDetalheDTO
            {
                Id = t.Id,
                Nome = t.Nome,
                Ano = t.Ano,
                ProfessorId = t.ProfessorId,
                ProfessorNome = t.Professor!.Nome,
                Alunos = t.Alunos
                    .OrderBy(a => a.Nome)
                    .Select(a => new AlunoNaTurmaDTO
                    {
                        Id = a.Id,
                        Nome = a.Nome,
                        Matricula = a.Matricula
                    }).ToList()
            })
            .FirstOrDefaultAsync();

        if (turma == null)
            return NotFound("Turma não encontrada.");

        return Ok(turma);
    }

    // PUT - Editar turma
    [HttpPut("{id}")]
    public async Task<IActionResult> EditarTurma(int id, SalvarTurmaDTO dto)
    {
        var turma = await _context.Turmas.FirstOrDefaultAsync(t => t.Id == id);

        if (turma == null)
            return NotFound("Turma não encontrada.");

        if (!await _context.Professores.AnyAsync(p => p.Id == dto.ProfessorId))
            return BadRequest("Professor não encontrado.");

        turma.Nome = dto.Nome;
        turma.Ano = dto.Ano;
        turma.ProfessorId = dto.ProfessorId;

        await _context.SaveChangesAsync();

        return Ok("Turma atualizada com sucesso!");
    }

    // DELETE - Excluir turma
    [HttpDelete("{id}")]
    public async Task<IActionResult> ExcluirTurma(int id)
    {
        var turma = await _context.Turmas.FirstOrDefaultAsync(t => t.Id == id);

        if (turma == null)
            return NotFound("Turma não encontrada.");

        if (await _context.Alunos.AnyAsync(a => a.TurmaId == id))
            return Conflict("Não é possível excluir: a turma ainda tem alunos.");

        _context.Turmas.Remove(turma);
        await _context.SaveChangesAsync();

        return Ok("Turma excluída com sucesso!");
    }
}
