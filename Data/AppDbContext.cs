using Microsoft.EntityFrameworkCore;
using PortfolioEscolar.Api.Models;

namespace PortfolioEscolar.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Professor> Professores { get; set; }
    public DbSet<Turma> Turmas { get; set; }
    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Projeto> Projetos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Usuario
        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(u => u.Nome).HasMaxLength(100);
            e.Property(u => u.Username).HasMaxLength(50);
            e.HasIndex(u => u.Username).IsUnique();
        });

        // Professor 1 -> N Turma
        modelBuilder.Entity<Professor>(e =>
        {
            e.Property(p => p.Nome).HasMaxLength(100);
            e.Property(p => p.Email).HasMaxLength(150);
            e.HasIndex(p => p.Email).IsUnique();
        });

        modelBuilder.Entity<Turma>(e =>
        {
            e.Property(t => t.Nome).HasMaxLength(100);
            e.HasOne(t => t.Professor)
             .WithMany(p => p.Turmas)
             .HasForeignKey(t => t.ProfessorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Turma 1 -> N Aluno
        modelBuilder.Entity<Aluno>(e =>
        {
            e.Property(a => a.Nome).HasMaxLength(100);
            e.Property(a => a.Email).HasMaxLength(150);
            e.Property(a => a.Matricula).HasMaxLength(20);
            e.HasIndex(a => a.Matricula).IsUnique();
            e.HasOne(a => a.Turma)
             .WithMany(t => t.Alunos)
             .HasForeignKey(a => a.TurmaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Aluno 1 -> N Projeto
        modelBuilder.Entity<Projeto>(e =>
        {
            e.Property(p => p.Titulo).HasMaxLength(150);
            e.Property(p => p.Descricao).HasMaxLength(2000);
            e.Property(p => p.LinkRepositorio).HasMaxLength(300);
            e.HasOne(p => p.Aluno)
             .WithMany(a => a.Projetos)
             .HasForeignKey(p => p.AlunoId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
