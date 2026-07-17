using System;
using System.Collections.Generic;

namespace MoralesAgustinCRUD.Models;

public partial class Usuario
{ 
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public virtual ICollection<Actividade> Actividades { get; set; } = new List<Actividade>();
}
