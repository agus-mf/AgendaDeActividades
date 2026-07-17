using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MoralesAgustinCRUD.Models;
using MoralesAgustinCRUD.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;


namespace MoralesAgustinCRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly CrudactividadesContext _DBContext;

        public HomeController(CrudactividadesContext context)
        {
            _DBContext = context;
        }

        /* public IActionResult Index()
         {
             List<Actividade> lista = _DBContext.Actividades.Include(c => c.oUsuario).ToList();
             return View(lista);
         }*/
        //
        public IActionResult Index()
        {
            // 1. Verificar sesión iniciada
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            string rol = HttpContext.Session.GetString("Rol");

            if (!usuarioId.HasValue)
            {
                return RedirectToAction("Login", "Home");
            }

            // 2. Cargar listas comunes
            List<Actividade> listaActividades;
            List<Usuario> listaUsuarios = _DBContext.Usuarios.ToList();

            // 3. Filtrar actividades según rol
            if (rol == "Persona")
            {
                // Persona: solo sus actividades
                listaActividades = _DBContext.Actividades
                    .Where(a => a.UsuarioId == usuarioId.Value)
                    .Include(a => a.oUsuario)
                    .ToList();

                return View("IndexPersona", listaActividades);
            }
            else
            {
                // Administrador: todas las actividades
                listaActividades = _DBContext.Actividades
                    .Include(a => a.oUsuario)
                    .ToList();

                // Pasar usuarios a la vista
                ViewBag.Usuarios = listaUsuarios;

                // Pasar rol del usuario logueado a la vista
                ViewBag.RolUsuario = rol;

                return View(listaActividades);
            }
        }
        //

        [HttpGet]
        public IActionResult Actividad_Detalle(int IdActividad)
        {
            //
            // Obtener datos del usuario logueado
            int usuarioIdLogueado = HttpContext.Session.GetInt32("UsuarioId") ?? 0;
            string rolUsuario = HttpContext.Session.GetString("Rol");

            // Preparar ViewModel
            var model = new ActividadVM
            {
                oActividades = new Actividade(),
                oListaUsuario = _DBContext.Usuarios.Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.Nombre
                }).ToList()
            };

            // Si es edición, cargar los datos
            if (IdActividad != 0)
            {
                model.oActividades = _DBContext.Actividades.Find(IdActividad);
            }

            // Pasar datos a la vista
            ViewBag.RolUsuario = rolUsuario;
            ViewBag.UsuarioId = usuarioIdLogueado;

            return View(model);
            //


            ActividadVM oActividadVM = new ActividadVM()
            {
                oActividades = new Actividade(),
                oListaUsuario = _DBContext.Usuarios.Select(user => new SelectListItem()
                {
                    Text = user.Nombre,
                    Value = user.Id.ToString()

                }).ToList()


            };
            Console.WriteLine("ID recibido en GET: " + IdActividad);
            if (IdActividad != 0) {
                Console.WriteLine("ID recibido en GET: " + IdActividad);
                oActividadVM.oActividades = _DBContext.Actividades.Find(IdActividad);


            }

            return View(oActividadVM);
        }

        [HttpPost]
        public IActionResult Actividad_Detalle(ActividadVM oActividadVM)
        {
            //
            
            //

            if (oActividadVM.oActividades.IdActividad == 0)
            {
                _DBContext.Actividades.Add(oActividadVM.oActividades);
            }
            else {
                _DBContext.Actividades.Update(oActividadVM.oActividades);

            }

            _DBContext.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Eliminar(int IdActividad)
        {
            Actividade oActividades = _DBContext.Actividades.Include(u => u.oUsuario).Where(a => a.IdActividad == IdActividad).FirstOrDefault();
            //
            if (oActividades == null)
            {
                return NotFound();
            }

            string rolUsuario = HttpContext.Session.GetString("Rol");

            if (rolUsuario != "Administrador")
            {
                // Persona no puede eliminar
                return RedirectToAction("Index", "Home");
            }
            //
            return View(oActividades);
        }

        [HttpPost]
        public IActionResult Eliminar(Actividade oActividades)
        {
            //
            string rolUsuario = HttpContext.Session.GetString("Rol");

            if (rolUsuario != "Administrador")
            {
                return RedirectToAction("Index", "Home");
            }

            var actividad = _DBContext.Actividades.Find(oActividades.IdActividad);
            //

            
            _DBContext.Actividades.Remove(oActividades);
            _DBContext.SaveChanges();


            return RedirectToAction("Index", "Home");
        }



        /*Funciones de los usuarios*/
        // GET: /Home/Usuario_Detalle
        [HttpGet]
        public IActionResult Usuario_Detalle(int id)
        {
            UsuarioVM oUsuarioVM = new UsuarioVM()
            {
                oUsuario = new Usuario(),
                oListaRol = new List<SelectListItem>
        {
            new SelectListItem { Value = "Administrador", Text = "Administrador" },
            new SelectListItem { Value = "Persona", Text = "Persona" }
        }
            };

            if (id != 0)
            {
                var usuario = _DBContext.Usuarios.Find(id);
                if (usuario != null)
                {
                    oUsuarioVM.oUsuario = usuario;
                }
            }

            return View(oUsuarioVM);
        }

        // POST: /Home/Usuario_Detalle
        [HttpPost]
        public IActionResult Usuario_Detalle(UsuarioVM oUsuarioVM)
        {
            if (ModelState.IsValid)
            {
                if (oUsuarioVM.oUsuario.Id == 0)
                {
                    _DBContext.Usuarios.Add(oUsuarioVM.oUsuario);
                }
                else
                {
                    _DBContext.Usuarios.Update(oUsuarioVM.oUsuario);
                }

                _DBContext.SaveChanges();
                return RedirectToAction("Index");
            }

            // Si hay error, recargar lista de roles
            oUsuarioVM.oListaRol = new List<SelectListItem>
    {
        new SelectListItem { Value = "Administrador", Text = "Administrador" },
        new SelectListItem { Value = "Persona", Text = "Persona" }
    };

            return View(oUsuarioVM);
        }

        // GET: /Home/EliminarUsuario
        [HttpGet]
        public IActionResult EliminarUsuario(int id)
        {
            var usuario = _DBContext.Usuarios.Find(id);
            return View(usuario);
        }

        // POST: /Home/EliminarUsuario
        [HttpPost]
        public IActionResult EliminarUsuario(Usuario usuario)
        {
            var usuarioBD = _DBContext.Usuarios.Find(usuario.Id);
            if (usuarioBD != null)
            {
                _DBContext.Usuarios.Remove(usuarioBD);
                _DBContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        /*Login*/
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginVM());
        }

        [HttpPost]
        public IActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                var usuario = _DBContext.Usuarios.FirstOrDefault(u => u.Email == model.Email);

                if (usuario != null && usuario.Contrasena == model.Contrasena)
                {
                    HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
                    HttpContext.Session.SetString("Rol", usuario.Rol);
                    HttpContext.Session.SetString("Nombre", usuario.Nombre);

                    return RedirectToAction("Index", "Home");
                }

                // ❌ No asignes ErrorMessage al modelo
                ModelState.AddModelError(string.Empty, "Email o contraseña incorrectos.");
            }

            return View(model);
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Limpia toda la sesión
            return RedirectToAction("Login", "Home");
        }



        //Portada
        [HttpGet]
        public IActionResult Portada()
        {
            return View();
        }

        public IActionResult LogoutPortada()
        {
       
            return RedirectToAction("Portada", "Home");
        }




        /*   public IActionResult Privacy()
           {
               return View();
           }*/

        //  [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        /*  public IActionResult Error()
          {
              return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
          }*/
    }
}
