using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SistemaManejoEmpleados.Application.Contracts;
using SistemaManejoEmpleados.Application.Services;
using SistemaManejoEmpleados.Domain.ExceptionMann;
using SistemaManejoEmpleados.Domain.Models;

namespace SistemaManejoEmpleados.WebApp.Controllers
{
    public class DepartamentosController : Controller
    {
        private readonly IDepartamentosService _departamentosService;

        public DepartamentosController(IDepartamentosService departamentosService)
        {
            _departamentosService = departamentosService;
        }

        // GET: Departamentos/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var lista = await _departamentosService.GetAll();
                return View(lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar la lista de departamentos: " + ex.Message;
                return View(new List<Departamentos>());
            }
        }

        // GET: Departamentos/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var dep = await _departamentosService.GetById(id);
                if (dep == null)
                {
                    ViewBag.Error = "El departamento no existe.";
                    return View(new Departamentos());
                }

                return View(dep);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar los detalles del departamento: " + ex.Message;
                return View(new Departamentos());
            }
        }

        // GET: Departamentos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Departamentos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Departamentos dep)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(dep);

                dep.FechaCreacion = DateTime.Now;
                await _departamentosService.Create(dep);

                var lista = await _departamentosService.GetAll();
                return View("Index", lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al crear el departamento: " + ex.Message;
                return View(dep);
            }
        }

        // GET: Departamentos/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var dep = await _departamentosService.GetById(id);
                if (dep == null)
                {
                    ViewBag.Error = "El departamento no existe.";
                    return View(new Departamentos());
                }

                return View(dep);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar el formulario de edición: " + ex.Message;
                return View(new Departamentos());
            }
        }

        // POST: Departamentos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Departamentos dep)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(dep);

                await _departamentosService.Update(dep);

                var lista = await _departamentosService.GetAll();
                return View("Index", lista);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al actualizar el departamento: " + ex.Message;
                return View(dep);
            }
        }

        // GET: Departamentos/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dep = await _departamentosService.GetById(id);
                if (dep == null)
                {
                    ViewBag.Error = "El departamento no existe.";
                    return View(new Departamentos());
                }

                return View(dep);
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error al cargar la vista de eliminación: " + ex.Message;
                return View(new Departamentos());
            }
        }

        // POST: Departamentos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int DepartamentoID)
        {
            try
            {
                await _departamentosService.Delete(DepartamentoID);

                var lista = await _departamentosService.GetAll();
                return View("Index", lista);
            }
            catch (Exception ex)
            {
                var dep = await _departamentosService.GetById(DepartamentoID);
                if (dep == null)
                    dep = new Departamentos();

                ViewBag.Error = "Error al eliminar el departamento: " + ex.Message;
                return View("Delete", dep);
            }
        }
    }
}
