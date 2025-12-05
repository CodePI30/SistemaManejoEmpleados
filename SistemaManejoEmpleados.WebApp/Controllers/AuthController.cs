using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.WebApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var token = await _authService.Login(model.Correo, model.Clave);

                if (token == null)
                {
                    ViewBag.Error = "Credenciales incorrectas.";
                    return View(model);
                }

                HttpContext.Response.Cookies.Append("AuthToken", token);

                return RedirectToAction("Index", "Home");
            }
            catch (ExceptionManager ex)
            {
                ViewBag.Error = ex.Message;
                return View(model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ocurrió un error inesperado. Intente nuevamente.";
                return View(model);
            }
        }

    }
}
