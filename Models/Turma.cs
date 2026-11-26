namespace PortfolioEscolar.Api.Models;

public class Turma
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public int Ano { get; set; }

    public int ProfessorId { get; set; }
    public Professor? Professor { get; set; }

    public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();
}
