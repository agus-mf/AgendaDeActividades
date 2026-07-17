using Microsoft.AspNetCore.Mvc;
using MoralesAgustinCRUD.Models;
using Microsoft.AspNetCore.Mvc;
using MoralesAgustinCRUD.Models;
using System.Linq;

namespace MoralesAgustinCRUD.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly CrudactividadesContext _DBContext;

        public UsuarioController(CrudactividadesContext context)
        {
            _DBContext = context;
        }

        [HttpGet]
        public IActionResult Detalle(int Id)
        {
            Usuario usuario = new Usuario();

            if (Id != 0)
            {
                usuario = _DBContext.Usuarios.Find(Id);
            }

            return View(usuario);
        }

        [HttpPost]
        public IActionResult Detalle(Usuario usuario)
        {
            if (usuario.Id == 0)
            {
                _DBContext.Usuarios.Add(usuario);
            }
            else
            {
                _DBContext.Usuarios.Update(usuario);
            }

            _DBContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Eliminar(int Id)
        {
            var usuario = _DBContext.Usuarios.FirstOrDefault(u => u.Id == Id);
            return View(usuario);
        }

        [HttpPost]
        public IActionResult Eliminar(Usuario usuario)
        {
            _DBContext.Usuarios.Remove(usuario);
            _DBContext.SaveChanges();
            return RedirectToAction("Index", "Home");
        }
    }
}
