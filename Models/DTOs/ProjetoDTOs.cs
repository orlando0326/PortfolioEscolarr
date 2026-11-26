using System.ComponentModel.DataAnnotations;

namespace PortfolioEscolar.Api.Models.DTOs;

public class SalvarProjetoDTO
{
    [Required, StringLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required, StringLength(2000)]
    public string Descricao { get; set; } = string.Empty;

    [Url, StringLength(300)]
    public string? LinkRepositorio { get; set; }

    [Range(1, int.MaxValue)]
    public int AlunoId { get; set; }
}

public class ResumoProjetoDTO
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? LinkRepositorio { get; set; }
    public DateTime DataCriacao { get; set; }
    public int AlunoId { get; set; }
    public string AlunoNome { get; set; } = string.Empty;
}
