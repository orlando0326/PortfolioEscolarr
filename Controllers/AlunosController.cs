using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEscolar.Api.Data;
using PortfolioEscolar.Api.Models;
using PortfolioEscolar.Api.Models.DTOs;

namespace PortfolioEscolar.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AlunosController : ControllerBase
{
    private readonly AppDbContext _context;

    public AlunosController(AppDbContext context)
    {
        _context = context;
    }

    // POST - Cadastrar aluno
    [HttpPost]
    public async Task<IActionResult> CriarAluno(SalvarAlunoDTO dto)
    {
        var turma = await _context.Turmas
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == dto.TurmaId);

        if (turma == null)
            return BadRequest("Turma não encontrada.");

        if (await _context.Alunos.AnyAsync(a => a.Matricula == dto.Matricula))
            return Conflict("Já existe um aluno com essa matrícula.");

        var aluno = new Aluno
        {
            Nome = dto.Nome,
            Email = dto.Email,
            Matricula = dto.Matricula,
            TurmaId = dto.TurmaId
        };

        _context.Alunos.Add(aluno);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterAluno), new { id = aluno.Id },
            new ResumoAlunoDTO
            {
                Id = aluno.Id,
                Nome = aluno.Nome,
                Email = aluno.Email,
                Matricula = aluno.Matricula,
                TurmaId = turma.Id,
                TurmaNome = turma.Nome,
                QuantidadeProjetos = 0
            });
    }

    // GET - Listar alunos (opcional: ?turmaId=1)
    [HttpGet]
    public async Task<IActionResult> ObterAlunos([FromQuery] int? turmaId)
    {
        var consulta = _context.Alunos.AsNoTracking();

        if (turmaId.HasValue)
            consulta = consulta.Where(a => a.TurmaId == turmaId.Value);

        var alunos = await consulta
            .OrderBy(a => a.Nome)
            .Select(a => new ResumoAlunoDTO
            {
                Id = a.Id,
                Nome = a.Nome,
                Email = a.Email,
                Matricula = a.Matricula,
                TurmaId = a.TurmaId,
                TurmaNome = a.Turma!.Nome,
                QuantidadeProjetos = a.Projetos.Count
            })
            .ToListAsync();

        return Ok(alunos);
    }

    // GET - Aluno com os projetos dele (portfólio)
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterAluno(int id)
    {
        var aluno = await _context.Alunos
            .AsNoTracking()
            .Where(a => a.Id == id)
            .Select(a => new AlunoPortfolioDTO
            {
                Id = a.Id,
                Nome = a.Nome,
                Email = a.Email,
                Matricula = a.Matricula,
                TurmaId = a.TurmaId,
                TurmaNome = a.Turma!.Nome,
                Projetos = a.Projetos
                    .OrderByDescending(p => p.DataCriacao)
                    .Select(p => new ProjetoNoAlunoDTO
                    {
                        Id = p.Id,
                        Titulo = p.Titulo,
                        Descricao = p.Descricao,
                        LinkRepositorio = p.LinkRepositorio,
                        DataCriacao = p.DataCriacao
                    }).ToList()
            })
            .FirstOrDefaultAsync();

        if (aluno == null)
            return NotFound("Aluno não encontrado.");

        return Ok(aluno);
    }

    // PUT - Editar aluno
    [HttpPut("{id}")]
    public async Task<IActionResult> EditarAluno(int id, SalvarAlunoDTO dto)
    {
        var aluno = await _context.Alunos.FirstOrDefaultAsync(a => a.Id == id);

        if (aluno == null)
            return NotFound("Aluno não encontrado.");

        if (!await _context.Turmas.AnyAsync(t => t.Id == dto.TurmaId))
            return BadRequest("Turma não encontrada.");

        if (await _context.Alunos.AnyAsync(a => a.Matricula == dto.Matricula && a.Id != id))
            return Conflict("Já existe um aluno com essa matrícula.");

        aluno.Nome = dto.Nome;
        aluno.Email = dto.Email;
        aluno.Matricula = dto.Matricula;
        aluno.TurmaId = dto.TurmaId;

        await _context.SaveChangesAsync();

        return Ok("Aluno atualizado com sucesso!");
    }

    // DELETE - Excluir aluno
    [HttpDelete("{id}")]
    public async Task<IActionResult> ExcluirAluno(int id)
    {
        var aluno = await _context.Alunos.FirstOrDefaultAsync(a => a.Id == id);

        if (aluno == null)
            return NotFound("Aluno não encontrado.");

        if (await _context.Projetos.AnyAsync(p => p.AlunoId == id))
            return Conflict("Não é possível excluir: o aluno ainda tem projetos.");

        _context.Alunos.Remove(aluno);
        await _context.SaveChangesAsync();

        return Ok("Aluno excluído com sucesso!");
    }
}
