using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Domain.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.Api.Controllers
{
    /// <summary>
    /// Controlador responsable de manejar la autenticación de usuarios
    /// dentro del sistema. Permite iniciar sesión y obtener tokens JWT.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        /// <summary>
        /// Constructor del controlador de autenticación.
        /// </summary>
        /// <param name="authService">Servicio de autenticación encargado de validar credenciales y generar tokens.</param>
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// Inicia sesión con las credenciales del usuario y devuelve un token JWT.
        /// </summary>
        /// <param name="model">Modelo con el correo y la clave del usuario.</param>
        /// <returns>
        /// Retorna <c>200 OK</c> si las credenciales son válidas,
        /// <c>401 Unauthorized</c> si son incorrectas,
        /// <c>400 BadRequest</c> si el modelo no es válido o hay un error controlado,
        /// y <c>500 InternalServerError</c> para errores inesperados.
        /// </returns>
        /// <remarks>
        /// Ejemplo de cuerpo enviado:
        /// 
        ///     POST /api/Auth/login
        ///     {
        ///         "correo": "usuario@dominio.com",
        ///         "clave": "123456"
        ///     }
        /// 
        /// Ejemplo de respuesta exitosa:
        /// 
        ///     {
        ///         "token": "JWT_TOKEN_GENERADO",
        ///         "message": "Inicio de sesión exitoso."
        ///     }
        /// </remarks>
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var token = await _authService.Login(model.Correo, model.Clave);

                if (token == null)
                    return Unauthorized(new { message = "Credenciales incorrectas." });

                return Ok(new
                {
                    token = token,
                    message = "Inicio de sesión exitoso."
                });
            }
            catch (ExceptionManager ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Ocurrió un error inesperado. Intente nuevamente."
                });
            }
        }
    }
}
