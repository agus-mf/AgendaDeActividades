using Microsoft.AspNetCore.Mvc.Rendering;

namespace MoralesAgustinCRUD.Models.ViewModels
{
    public class UsuarioVM
    {
        public Usuario oUsuario { get; set; } = new Usuario();
        public List<SelectListItem> oListaRol { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "Administrador", Text = "Administrador" },
            new SelectListItem { Value = "Persona", Text = "Persona" }
        };
    }
}