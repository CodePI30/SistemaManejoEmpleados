using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.Api.Controllers
{
    /// <summary>
    /// Controlador para la gestión de usuarios del sistema.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public UsuariosController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        /// <summary>
        /// Obtiene la lista completa de usuarios.
        /// </summary>
        /// <returns>Lista de usuarios registrados.</returns>
        /// <response code="200">Devuelve la lista de usuarios.</response>
        /// <response code="500">Error interno al obtener los datos.</response>
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var usuarios = await _usuarioService.GetAll();
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al cargar los usuarios: {ex.Message}");
            }
        }

        /// <summary>
        /// Obtiene un usuario específico por su ID.
        /// </summary>
        /// <param name="id">ID del usuario.</param>
        /// <returns>Objeto usuario encontrado.</returns>
        /// <response code="200">Usuario encontrado.</response>
        /// <response code="404">Usuario no existe.</response>
        /// <response code="500">Error interno.</response>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var usuario = await _usuarioService.GetById(id);
                if (usuario == null)
                    return NotFound("Usuario no encontrado.");

                return Ok(usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al obtener el usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Crea un nuevo usuario en el sistema.
        /// </summary>
        /// <param name="usuario">Objeto usuario a registrar.</param>
        /// <returns>Usuario creado.</returns>
        /// <response code="201">Usuario creado correctamente.</response>
        /// <response code="400">Datos inválidos.</response>
        /// <response code="500">Error en el proceso.</response>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Usuario usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest("Completa todos los campos correctamente.");

            try
            {
                usuario.Rol = "Admin";
                usuario.Estado = true;
                usuario.FechaCreacion = DateTime.UtcNow;
                usuario.UltimoAcceso = null;

                await _usuarioService.Create(usuario);

                return CreatedAtAction(nameof(GetById), new { id = usuario.UsuarioID }, usuario);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al registrar el usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Actualiza la información de un usuario existente.
        /// </summary>
        /// <param name="id">ID del usuario a actualizar.</param>
        /// <param name="usuario">Datos nuevos del usuario.</param>
        /// <returns>Confirmación de actualización.</returns>
        /// <response code="200">Usuario actualizado.</response>
        /// <response code="400">Datos inválidos.</response>
        /// <response code="500">Error interno.</response>
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Usuario usuario)
        {
            if (!ModelState.IsValid)
                return BadRequest("Corrige los errores del modelo.");

            try
            {
                usuario.UsuarioID = id;
                usuario.Rol = "Admin";

                await _usuarioService.Update(usuario);

                return Ok("Usuario actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al actualizar el usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Elimina un usuario por su ID.
        /// </summary>
        /// <param name="id">ID del usuario.</param>
        /// <returns>Mensaje de confirmación.</returns>
        /// <response code="200">Usuario eliminado.</response>
        /// <response code="500">Error interno.</response>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _usuarioService.Delete(id);
                return Ok("Usuario eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al eliminar el usuario: {ex.Message}");
            }
        }
    }
}
