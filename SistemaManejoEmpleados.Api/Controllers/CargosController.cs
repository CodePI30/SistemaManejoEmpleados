using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.Api.Controllers
{
    /// <summary>
    /// Controlador encargado de gestionar los cargos del sistema.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CargosController : ControllerBase
    {
        private readonly ICargosService _cargosService;

        /// <summary>
        /// Constructor para inyectar el servicio de cargos.
        /// </summary>
        /// <param name="cargosService">Servicio para operaciones relacionadas con cargos.</param>
        public CargosController(ICargosService cargosService)
        {
            _cargosService = cargosService;
        }

        /// <summary>
        /// Obtiene la lista completa de cargos registrados.
        /// </summary>
        /// <returns>Lista de cargos.</returns>
        /// <response code="200">Retorna la lista de cargos.</response>
        /// <response code="500">Error al procesar la solicitud.</response>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cargos>>> GetAll()
        {
            try
            {
                var cargos = await _cargosService.GetAll();
                return Ok(cargos);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al obtener los cargos.", ex);
            }
        }

        /// <summary>
        /// Obtiene un cargo específico por su ID.
        /// </summary>
        /// <param name="id">ID del cargo.</param>
        /// <returns>Información del cargo solicitado.</returns>
        /// <response code="200">Retorna el cargo solicitado.</response>
        /// <response code="404">No existe un cargo con el ID especificado.</response>
        /// <response code="500">Error interno al obtener el cargo.</response>
        [HttpGet("{id}")]
        public async Task<ActionResult<Cargos>> GetById(int id)
        {
            try
            {
                var cargo = await _cargosService.GetById(id);

                if (cargo == null)
                    return NotFound(new { message = "El cargo no existe." });

                return Ok(cargo);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "Error al obtener el cargo." });
            }
        }

        /// <summary>
        /// Crea un nuevo cargo en el sistema.
        /// </summary>
        /// <param name="model">Objeto cargo a registrar.</param>
        /// <returns>El cargo creado.</returns>
        /// <response code="201">Cargo creado correctamente.</response>
        /// <response code="400">El modelo enviado es inválido.</response>
        /// <response code="500">Error al crear el cargo.</response>
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Cargos model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                model.FechaCreacion = DateTime.Now;

                await _cargosService.Create(model);

                return CreatedAtAction(nameof(GetById), new { id = model.CargoID }, model);
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al crear el cargo.", ex);
            }
        }

        /// <summary>
        /// Actualiza un cargo existente.
        /// </summary>
        /// <param name="id">ID del cargo que se desea actualizar.</param>
        /// <param name="model">Objeto con los datos actualizados.</param>
        /// <returns>Respuesta vacía si la actualización fue exitosa.</returns>
        /// <response code="204">Cargo actualizado correctamente.</response>
        /// <response code="400">El ID no coincide o el modelo es inválido.</response>
        /// <response code="404">Cargo no encontrado.</response>
        /// <response code="500">Error al actualizar el cargo.</response>
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] Cargos model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (id != model.CargoID)
                    return BadRequest(new { message = "El ID del cargo no coincide." });

                var existing = await _cargosService.GetById(id);
                if (existing == null)
                    return NotFound(new { message = "El cargo no existe." });

                await _cargosService.Update(model);

                return NoContent();
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al actualizar el cargo.", ex);
            }
        }

        /// <summary>
        /// Elimina un cargo del sistema.
        /// </summary>
        /// <param name="id">ID del cargo a eliminar.</param>
        /// <returns>Respuesta vacía si la eliminación fue exitosa.</returns>
        /// <response code="204">Cargo eliminado correctamente.</response>
        /// <response code="404">Cargo no encontrado.</response>
        /// <response code="500">Error al eliminar el cargo.</response>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var existing = await _cargosService.GetById(id);

                if (existing == null)
                    return NotFound(new { message = "El cargo no existe." });

                await _cargosService.Delete(id);

                return NoContent();
            }
            catch (Exception ex)
            {
                throw new ExceptionManager("Error al eliminar el cargo.", ex);
            }
        }
    }
}
