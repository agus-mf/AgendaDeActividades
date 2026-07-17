using Microsoft.AspNetCore.Mvc.Rendering;

namespace MoralesAgustinCRUD.Models.ViewModels
{
    public class ActividadVM
    {
        public Actividade oActividades { get; set; } = new Actividade(); // Inicializa un objeto vacío
        public List<SelectListItem> oListaUsuario { get; set; } = new List<SelectListItem>(); // Inicializa lista vacía
    }
}
