using System;
using System.Collections.Generic;

namespace MoralesAgustinCRUD.Models;

public partial class Actividade
{
    public int IdActividad { get; set; }

    public string Titulo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateOnly FechaVencimiento { get; set; }

    public string Estado { get; set; } = null!;

    public int UsuarioId { get; set; }

    public virtual Usuario oUsuario { get; set; } = null!;
}
