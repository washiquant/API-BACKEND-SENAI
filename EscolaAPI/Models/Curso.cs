using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EscolaAPI.Models;

public partial class Curso
{
    public int CodigoCurso { get; set; }

    [Required(ErrorMessage = "O nome do curso é obrigatório.")]
    [StringLength(50, ErrorMessage = "O nome do curso deve ter no máximo 50 caracteres.")]
    public string Nome { get; set; } = null!;

    [Range(1, 1000, ErrorMessage = "A carga horária deve estar entre 1 e 1000 horas.")]
    public short CargaHoraria { get; set; }

    public int RegistroProfessor { get; set; }

    public virtual ICollection<Matricula> Matricula { get; set; } = new List<Matricula>();

    public virtual Professor RegistroProfessorNavigation { get; set; } = null!;
}
