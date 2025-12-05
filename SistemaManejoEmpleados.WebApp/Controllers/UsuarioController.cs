using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.WebApp.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        // GET: UsuarioController
        public async Task<IActionResult> Index()
        {
            try
            {
                var usuarios = await _usuarioService.GetAll();
                return View(usuarios);
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al cargar los usuarios: {ex.Message}";
                ViewBag.MessageType = "danger";
                return View(new List<Usuario>());
            }
        }

        // GET: UsuarioController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var usuario = await _usuarioService.GetById(id);
                if (usuario == null)
                {
                    ViewBag.Message = "Usuario no encontrado.";
                    ViewBag.MessageType = "warning";
                    return RedirectToAction(nameof(Index));
                }
                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al obtener el usuario: {ex.Message}";
                ViewBag.MessageType = "danger";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: UsuarioController/Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Por favor completa todos los campos correctamente.";
                ViewBag.MessageType = "warning";
                return View(usuario);
            }

            try
            {
                // Valores automáticos
                usuario.Rol = "Admin";
                usuario.Estado = true;
                usuario.FechaCreacion = DateTime.UtcNow;
                usuario.UltimoAcceso = null;

                await _usuarioService.Create(usuario);

                ViewBag.Message = "Usuario registrado correctamente.";
                ViewBag.MessageType = "success";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al registrar usuario: {ex.Message}";
                ViewBag.MessageType = "danger";
                return View(usuario);
            }
        }

        // GET: UsuarioController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var usuario = await _usuarioService.GetById(id);
                if (usuario == null)
                {
                    ViewBag.Message = "Usuario no encontrado.";
                    ViewBag.MessageType = "warning";
                    return RedirectToAction(nameof(Index));
                }
                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al cargar usuario: {ex.Message}";
                ViewBag.MessageType = "danger";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Usuario usuario)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Message = "Por favor corrige los errores del formulario.";
                ViewBag.MessageType = "warning";
                return View(usuario);
            }

            try
            {
                usuario.UsuarioID = id;
                usuario.Rol = "Admin";
                await _usuarioService.Update(usuario);

                ViewBag.Message = "Usuario actualizado correctamente.";
                ViewBag.MessageType = "success";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al actualizar usuario: {ex.Message}";
                ViewBag.MessageType = "danger";
                return View(usuario);
            }
        }

        // GET: UsuarioController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var usuario = await _usuarioService.GetById(id);
                if (usuario == null)
                {
                    ViewBag.Message = "Usuario no encontrado.";
                    ViewBag.MessageType = "warning";
                    return RedirectToAction(nameof(Index));
                }
                return View(usuario);
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al cargar usuario: {ex.Message}";
                ViewBag.MessageType = "danger";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int UsuarioID)
        {
            try
            {
                await _usuarioService.Delete(UsuarioID);
                ViewBag.Message = "Usuario eliminado correctamente.";
                ViewBag.MessageType = "success";
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"Error al eliminar usuario: {ex.Message}";
                ViewBag.MessageType = "danger";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
