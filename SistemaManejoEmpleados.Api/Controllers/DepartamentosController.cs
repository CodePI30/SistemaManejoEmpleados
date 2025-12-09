using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.Api.Controllers
{
    /// <summary>
    /// Controlador encargado de gestionar los departamentos dentro del sistema.
    /// Proporciona operaciones CRUD y requiere autenticación mediante token JWT.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DepartamentosController : ControllerBase
    {
        private readonly IDepartamentosService _departamentosService;

        /// <summary>
        /// Constructor del controlador de departamentos.
        /// </summary>
        /// <param name="departamentosService">Servicio encargado de la gestión de departamentos.</param>
        public DepartamentosController(IDepartamentosService departamentosService)
        {
            _departamentosService = departamentosService;
        }

        /// <summary>
        /// Obtiene la lista completa de departamentos registrados.
        /// </summary>
        /// <returns>Lista de departamentos.</returns>
        /// <response code="200">Lista obtenida correctamente.</response>
        /// <response code="500">Error inesperado.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Departamentos>>> GetAll()
        {
            try
            {
                var lista = await _departamentosService.GetAll();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al obtener la lista de departamentos.", ex);
            }
        }

        /// <summary>
        /// Obtiene un departamento específico por su ID.
        /// </summary>
        /// <param name="id">ID del departamento a consultar.</param>
        /// <returns>Departamento encontrado.</returns>
        /// <response code="200">Departamento encontrado.</response>
        /// <response code="404">El departamento no existe.</response>
        /// <response code="500">Error inesperado.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<Departamentos>> GetById(int id)
        {
            try
            {
                var dep = await _departamentosService.GetById(id);
                if (dep == null)
                    return NotFound(new { message = "El departamento no existe." });

                return Ok(dep);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Error al cargar los detalles del departamento." });
            }
        }

        /// <summary>
        /// Crea un nuevo departamento en el sistema.
        /// </summary>
        /// <param name="dep">Objeto de tipo Departamentos a registrar.</param>
        /// <returns>Departamento creado.</returns>
        /// <response code="201">Departamento creado correctamente.</response>
        /// <response code="400">Datos inválidos.</response>
        /// <response code="500">Error inesperado.</response>
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Departamentos dep)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                dep.FechaCreacion = DateTime.Now;

                await _departamentosService.Create(dep);

                return CreatedAtAction(nameof(GetById), new { id = dep.DepartamentoID }, dep);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al crear el departamento.", ex);
            }
        }

        /// <summary>
        /// Actualiza los datos de un departamento existente.
        /// </summary>
        /// <param name="id">ID del departamento a actualizar.</param>
        /// <param name="dep">Objeto con los nuevos datos del departamento.</param>
        /// <returns>Sin contenido.</returns>
        /// <response code="204">Departamento actualizado correctamente.</response>
        /// <response code="400">Datos inválidos o inconsistencia en el ID.</response>
        /// <response code="404">Departamento no encontrado.</response>
        /// <response code="500">Error inesperado.</response>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] Departamentos dep)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (id != dep.DepartamentoID)
                    return BadRequest(new { message = "El ID del departamento no coincide." });

                var existente = await _departamentosService.GetById(id);
                if (existente == null)
                    return NotFound(new { message = "El departamento no existe." });

                await _departamentosService.Update(dep);

                return NoContent();
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al actualizar el departamento.", ex);
            }
        }

        /// <summary>
        /// Elimina un departamento existente usando su ID.
        /// </summary>
        /// <param name="id">ID del departamento a eliminar.</param>
        /// <returns>Sin contenido.</returns>
        /// <response code="204">Departamento eliminado correctamente.</response>
        /// <response code="404">Departamento no encontrado.</response>
        /// <response code="500">Error inesperado.</response>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var dep = await _departamentosService.GetById(id);
                if (dep == null)
                    return NotFound(new { message = "El departamento no existe." });

                await _departamentosService.Delete(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al eliminar el departamento.", ex);
            }
        }
    }
}
