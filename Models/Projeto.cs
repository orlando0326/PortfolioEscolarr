namespace PortfolioEscolar.Api.Models;

public class Projeto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? LinkRepositorio { get; set; }
    public DateTime DataCriacao { get; set; }

    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }
}
