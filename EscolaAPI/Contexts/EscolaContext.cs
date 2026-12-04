using System;
using System.Collections.Generic;
using EscolaAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Contexts;

public partial class EscolaContext : DbContext
{
    public EscolaContext(DbContextOptions<EscolaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aluno> Aluno { get; set; }

    public virtual DbSet<Curso> Curso { get; set; }

    public virtual DbSet<EspecialidadeProfessor> EspecialidadeProfessor { get; set; }

    public virtual DbSet<Matricula> Matricula { get; set; }

    public virtual DbSet<Professor> Professor { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aluno>(entity =>
        {
            entity.HasKey(e => e.Matricula).HasName("PK__ALUNO__30962D141E2A2310");

            entity.ToTable("ALUNO");

            entity.HasIndex(e => e.Email, "UQ_Aluno_Email").IsUnique();

            entity.Property(e => e.Matricula)
                .ValueGeneratedNever()
                .HasColumnName("matricula");
            entity.Property(e => e.DataNascimento).HasColumnName("data_nascimento");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nome");
        });

        modelBuilder.Entity<Curso>(entity =>
        {
            entity.HasKey(e => e.CodigoCurso).HasName("PK__CURSO__967F7C6A70EFFF0B");

            entity.ToTable("CURSO");

            entity.HasIndex(e => e.Nome, "UQ__CURSO__6F71C0DCE75A818F").IsUnique();

            entity.Property(e => e.CodigoCurso)
                .ValueGeneratedNever()
                .HasColumnName("codigo_curso");
            entity.Property(e => e.CargaHoraria).HasColumnName("carga_horaria");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.RegistroProfessor).HasColumnName("registro_professor");

            entity.HasOne(d => d.RegistroProfessorNavigation).WithMany(p => p.Curso)
                .HasForeignKey(d => d.RegistroProfessor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_curso_professor");
        });

        modelBuilder.Entity<EspecialidadeProfessor>(entity =>
        {
            entity.HasKey(e => new { e.RegistroProfessor, e.Especialidade }).HasName("pk_especialidade_professor");

            entity.ToTable("ESPECIALIDADE_PROFESSOR");

            entity.Property(e => e.RegistroProfessor).HasColumnName("registro_professor");
            entity.Property(e => e.Especialidade)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("especialidade");

            entity.HasOne(d => d.RegistroProfessorNavigation).WithMany(p => p.EspecialidadeProfessor)
                .HasForeignKey(d => d.RegistroProfessor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_especialidade_professor");
        });

        modelBuilder.Entity<Matricula>(entity =>
        {
            entity.HasKey(e => e.MatriculaAluno).HasName("PK__MATRICUL__1EB6ED698927C85A");

            entity.ToTable("MATRICULA");

            entity.Property(e => e.MatriculaAluno)
                .ValueGeneratedNever()
                .HasColumnName("matricula_aluno");
            entity.Property(e => e.CodigoCurso).HasColumnName("codigo_curso");
            entity.Property(e => e.DataMatricula)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("data_matricula");

            entity.HasOne(d => d.CodigoCursoNavigation).WithMany(p => p.Matricula)
                .HasForeignKey(d => d.CodigoCurso)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_matricula_codigo_curso");
        });

        modelBuilder.Entity<Professor>(entity =>
        {
            entity.HasKey(e => e.RegistroProfessor).HasName("PK__PROFESSO__5716BF628EDE6A69");

            entity.ToTable("PROFESSOR");

            entity.HasIndex(e => e.Email, "UQ__PROFESSO__AB6E61645B740F58").IsUnique();

            entity.Property(e => e.RegistroProfessor)
                .ValueGeneratedNever()
                .HasColumnName("registro_professor");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nome");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF976D0FE3D1");

            entity.Property(e => e.IdUsuario).HasDefaultValueSql("(newid())");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Perfil)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("PERFIL");
            entity.Property(e => e.Senha)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
