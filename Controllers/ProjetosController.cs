using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioEscolar.Api.Data;
using PortfolioEscolar.Api.Models;
using PortfolioEscolar.Api.Models.DTOs;

namespace PortfolioEscolar.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProjetosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjetosController(AppDbContext context)
    {
        _context = context;
    }

    // POST - Criar projeto
    [HttpPost]
    public async Task<IActionResult> CriarProjeto(SalvarProjetoDTO dto)
    {
        var aluno = await _context.Alunos
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == dto.AlunoId);

        if (aluno == null)
            return BadRequest("Aluno não encontrado.");

        var projeto = new Projeto
        {
            Titulo = dto.Titulo,
            Descricao = dto.Descricao,
            LinkRepositorio = dto.LinkRepositorio,
            DataCriacao = DateTime.Now,
            AlunoId = dto.AlunoId
        };

        _context.Projetos.Add(projeto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(ObterProjeto), new { id = projeto.Id },
            new ResumoProjetoDTO
            {
                Id = projeto.Id,
                Titulo = projeto.Titulo,
                Descricao = projeto.Descricao,
                LinkRepositorio = projeto.LinkRepositorio,
                DataCriacao = projeto.DataCriacao,
                AlunoId = aluno.Id,
                AlunoNome = aluno.Nome
            });
    }

    // GET - Listar projetos (opcional: ?alunoId=1)
    [HttpGet]
    public async Task<IActionResult> ObterProjetos([FromQuery] int? alunoId)
    {
        var consulta = _context.Projetos.AsNoTracking();

        if (alunoId.HasValue)
            consulta = consulta.Where(p => p.AlunoId == alunoId.Value);

        var projetos = await consulta
            .OrderByDescending(p => p.DataCriacao)
            .Select(p => new ResumoProjetoDTO
            {
                Id = p.Id,
                Titulo = p.Titulo,
                Descricao = p.Descricao,
                LinkRepositorio = p.LinkRepositorio,
                DataCriacao = p.DataCriacao,
                AlunoId = p.AlunoId,
                AlunoNome = p.Aluno!.Nome
            })
            .ToListAsync();

        return Ok(projetos);
    }

    // GET - Um projeto
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterProjeto(int id)
    {
        var projeto = await _context.Projetos
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new ResumoProjetoDTO
            {
                Id = p.Id,
                Titulo = p.Titulo,
                Descricao = p.Descricao,
                LinkRepositorio = p.LinkRepositorio,
                DataCriacao = p.DataCriacao,
                AlunoId = p.AlunoId,
                AlunoNome = p.Aluno!.Nome
            })
            .FirstOrDefaultAsync();

        if (projeto == null)
            return NotFound("Projeto não encontrado.");

        return Ok(projeto);
    }

    // PUT - Editar projeto
    [HttpPut("{id}")]
    public async Task<IActionResult> EditarProjeto(int id, SalvarProjetoDTO dto)
    {
        var projeto = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == id);

        if (projeto == null)
            return NotFound("Projeto não encontrado.");

        if (!await _context.Alunos.AnyAsync(a => a.Id == dto.AlunoId))
            return BadRequest("Aluno não encontrado.");

        projeto.Titulo = dto.Titulo;
        projeto.Descricao = dto.Descricao;
        projeto.LinkRepositorio = dto.LinkRepositorio;
        projeto.AlunoId = dto.AlunoId;

        await _context.SaveChangesAsync();

        return Ok("Projeto atualizado com sucesso!");
    }

    // DELETE - Excluir projeto
    [HttpDelete("{id}")]
    public async Task<IActionResult> ExcluirProjeto(int id)
    {
        var projeto = await _context.Projetos.FirstOrDefaultAsync(p => p.Id == id);

        if (projeto == null)
            return NotFound("Projeto não encontrado.");

        _context.Projetos.Remove(projeto);
        await _context.SaveChangesAsync();

        return Ok("Projeto excluído com sucesso!");
    }
}
