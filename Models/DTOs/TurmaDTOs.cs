using System.ComponentModel.DataAnnotations;

namespace PortfolioEscolar.Api.Models.DTOs;

public class SalvarTurmaDTO
{
    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Range(2000, 2100)]
    public int Ano { get; set; }

    [Range(1, int.MaxValue)]
    public int ProfessorId { get; set; }
}

public class ResumoTurmaDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Ano { get; set; }
    public int ProfessorId { get; set; }
    public string ProfessorNome { get; set; } = string.Empty;
    public int QuantidadeAlunos { get; set; }
}

public class AlunoNaTurmaDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
}

public class TurmaDetalheDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Ano { get; set; }
    public int ProfessorId { get; set; }
    public string ProfessorNome { get; set; } = string.Empty;
    public List<AlunoNaTurmaDTO> Alunos { get; set; } = new();
}
