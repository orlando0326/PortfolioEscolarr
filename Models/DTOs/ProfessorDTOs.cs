using System.ComponentModel.DataAnnotations;

namespace PortfolioEscolar.Api.Models.DTOs;

// Usado no POST (criar) e no PUT (editar)
public class SalvarProfessorDTO
{
    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;
}

public class ResumoProfessorDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int QuantidadeTurmas { get; set; }
}

public class TurmaNoProfessorDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Ano { get; set; }
}

public class ProfessorDetalheDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<TurmaNoProfessorDTO> Turmas { get; set; } = new();
}
