using System.ComponentModel.DataAnnotations;

namespace PortfolioEscolar.Api.Models.DTOs;

public class SalvarAlunoDTO
{
    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Matricula { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int TurmaId { get; set; }
}

public class ResumoAlunoDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public int TurmaId { get; set; }
    public string TurmaNome { get; set; } = string.Empty;
    public int QuantidadeProjetos { get; set; }
}

public class ProjetoNoAlunoDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? LinkRepositorio { get; set; }
    public DateTime DataCriacao { get; set; }
}

// Aluno com todos os projetos dele (o "portfólio")
public class AlunoPortfolioDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public int TurmaId { get; set; }
    public string TurmaNome { get; set; } = string.Empty;
    public List<ProjetoNoAlunoDTO> Projetos { get; set; } = new();
}
