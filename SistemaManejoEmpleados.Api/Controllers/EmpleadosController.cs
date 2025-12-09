using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.Api.Controllers
{
    /// <summary>
    /// Controlador encargado de gestionar las operaciones relacionadas con empleados.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EmpleadosController : ControllerBase
    {
        private readonly IEmpleadosService _empleadosService;

        /// <summary>
        /// Inicializa una nueva instancia del controlador de empleados.
        /// </summary>
        /// <param name="empleadosService">Servicio encargado de la lógica de empleados.</param>
        public EmpleadosController(IEmpleadosService empleadosService)
        {
            _empleadosService = empleadosService;
        }

        /// <summary>
        /// Obtiene la lista completa de empleados registrados.
        /// </summary>
        /// <returns>Una lista de empleados.</returns>
        /// <response code="200">Retorna la lista de empleados.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Empleados>>> GetAll()
        {
            var empleados = await _empleadosService.GetAll();
            return Ok(empleados);
        }

        /// <summary>
        /// Obtiene los detalles de un empleado específico.
        /// </summary>
        /// <param name="id">ID del empleado a buscar.</param>
        /// <returns>El empleado encontrado.</returns>
        /// <response code="200">Empleado encontrado exitosamente.</response>
        /// <response code="404">No existe un empleado con el ID especificado.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<Empleados>> GetById(int id)
        {
            var emp = await _empleadosService.GetById(id);

            if (emp == null)
                return NotFound(new { message = "Empleado no encontrado." });

            return Ok(emp);
        }

        /// <summary>
        /// Crea un nuevo empleado.
        /// </summary>
        /// <param name="emp">Objeto empleado con los datos a registrar.</param>
        /// <returns>Empleado creado.</returns>
        /// <response code="201">Empleado creado correctamente.</response>
        /// <response code="400">El modelo enviado no es válido.</response>
        /// <response code="500">Error al crear el empleado.</response>
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Empleados emp)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                emp.AFPImporte = 0;
                emp.ARSImporte = 0;
                emp.ISRImporte = 0;

                await _empleadosService.Create(emp);

                return CreatedAtAction(nameof(GetById), new { id = emp.EmpleadoID }, emp);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error al crear el empleado: {ex.Message}" });
            }
        }

        /// <summary>
        /// Actualiza los datos de un empleado existente.
        /// </summary>
        /// <param name="id">ID del empleado a actualizar.</param>
        /// <param name="emp">Objeto empleado con los nuevos datos.</param>
        /// <returns>Ningún contenido.</returns>
        /// <response code="204">Empleado actualizado correctamente.</response>
        /// <response code="400">El modelo no es válido.</response>
        /// <response code="404">No se encontró el empleado.</response>
        /// <response code="500">Ocurrió un error al actualizar el empleado.</response>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] Empleados emp)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existente = await _empleadosService.GetById(id);

            if (existente == null)
                return NotFound(new { message = "Empleado no encontrado." });

            try
            {
                emp.EmpleadoID = id;
                await _empleadosService.Update(emp);

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error al actualizar el empleado: {ex.Message}" });
            }
        }

        /// <summary>
        /// Elimina un empleado del sistema.
        /// </summary>
        /// <param name="id">ID del empleado a eliminar.</param>
        /// <returns>Ningún contenido.</returns>
        /// <response code="204">Empleado eliminado correctamente.</response>
        /// <response code="404">No existe el empleado a eliminar.</response>
        /// <response code="500">Error al eliminar el empleado.</response>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var emp = await _empleadosService.GetById(id);

            if (emp == null)
                return NotFound(new { message = "Empleado no encontrado." });

            try
            {
                await _empleadosService.Delete(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"No se pudo eliminar el empleado: {ex.Message}" });
            }
        }
    }
}
