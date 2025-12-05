using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.WebApp.Controllers
{
    public class EmpleadosController : Controller
    {
        private readonly IEmpleadosService _empleadosService;
        private readonly IDepartamentosService _departamentosService;
        private readonly ICargosService _cargosService;

        public EmpleadosController(
            IEmpleadosService empleadosService,
            IDepartamentosService departamentosService,
            ICargosService cargosService)
        {
            _empleadosService = empleadosService;
            _departamentosService = departamentosService;
            _cargosService = cargosService;
        }

        private async Task CargarDropdowns()
        {
            ViewBag.Departamentos = await _departamentosService.GetAll();
            ViewBag.Cargos = await _cargosService.GetAll();
            ViewBag.Estados = new List<string> { "Activo", "Inactivo", "Suspendido", "Despedido" };
        }

        public async Task<IActionResult> Index()
        {
            var empleados = await _empleadosService.GetAll();

            await CargarDropdowns();

            return View(empleados);
        }

        public async Task<IActionResult> Details(int id)
        {
            var emp = await _empleadosService.GetById(id);
            if (emp == null)
            {
                ViewBag.Error = "Empleado no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            await CargarDropdowns();

            return View(emp);
        }


        public async Task<IActionResult> Create()
        {
            await CargarDropdowns();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Empleados emp)
        {
            await CargarDropdowns();

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Hay errores en el formulario. Revísalo nuevamente.";
                return View(emp);
            }

            try
            {
                emp.AFPImporte = 0;
                emp.ARSImporte = 0;
                emp.ISRImporte = 0;

                await _empleadosService.Create(emp);
                ViewBag.Success = "Empleado registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Ocurrió un error: {ex.Message}";
                return View(emp);
            }
        }


        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _empleadosService.GetById(id);
            if (emp == null)
                return RedirectToAction(nameof(Index));

            await CargarDropdowns();
            return View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Empleados emp)
        {
            await CargarDropdowns();

            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Debes corregir los errores del formulario.";
                return View(emp);
            }

            try
            {
                emp.EmpleadoID = id;
                await _empleadosService.Update(emp);
                ViewBag.Success = "Empleado actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Aquí mostramos el error bonito en la misma vista
                ViewBag.Error = $"Ocurrió un error: {ex.Message}";
                return View(emp);
            }
        }


        public async Task<IActionResult> Delete(int id)
        {
            var emp = await _empleadosService.GetById(id);

            if (emp == null)
            {
                ViewBag.Error = "Empleado no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            return View(emp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int EmpleadoID)
        {
            try
            {
                await _empleadosService.Delete(EmpleadoID);
                TempData["Success"] = "Empleado eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"No se pudo eliminar el empleado: {ex.Message}";
                return RedirectToAction(nameof(Delete), new { EmpleadoID });
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
