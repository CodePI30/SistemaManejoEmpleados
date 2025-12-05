using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Domain.Models;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.ExceptionMann;


namespace SistemaManejoEmpleados.WebApp.Controllers
{
    public class CargosController : Controller
    {
        private readonly ICargosService _cargosService;

        public CargosController(ICargosService cargosService)
        {
            _cargosService = cargosService;
        }

        // GET: CargosController
        public async Task<IActionResult> Index()
        {
            try
            {
                var cargos = await _cargosService.GetAll();
                return View(cargos);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar la lista de cargos.";
                throw new ExceptionManager("Error en Index de CargosController", ex);
            }
        }

        // GET: CargosController/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var cargo = await _cargosService.GetById(id);

                if (cargo == null)
                {
                    ViewBag.Error = "El cargo no existe.";
                    return RedirectToAction(nameof(Index));
                }

                return View(cargo);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar los detalles del cargo.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: CargosController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CargosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Cargos model)
        {
            try
            {
                model.FechaCreacion = DateTime.Now;

                if (!ModelState.IsValid)
                    return View(model);

                await _cargosService.Create(model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Ocurrió un error al crear el cargo.";
                throw new ExceptionManager("Error en Create de CargosController", ex);
            }
        }

        // GET: CargosController/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var cargo = await _cargosService.GetById(id);

                if (cargo == null)
                {
                    ViewBag.Error = "El cargo no existe.";
                    return RedirectToAction(nameof(Index));
                }

                return View(cargo);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar el formulario de edición.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: CargosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Cargos model)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(model);

                await _cargosService.Update(model);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al actualizar el cargo.";
                throw new ExceptionManager("Error en Edit de CargosController", ex);
            }
        }

        // GET: CargosController/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var cargo = await _cargosService.GetById(id);

                if (cargo == null)
                {
                    ViewBag.Error = "El cargo no existe.";
                    return RedirectToAction(nameof(Index));
                }

                return View(cargo);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar la vista de eliminación.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: CargosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int CargoID)
        {
            try
            {
                await _cargosService.Delete(CargoID);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al eliminar el cargo.";
                throw new ExceptionManager("Error en Delete de CargosController", ex);
            }
        }
    }
}
