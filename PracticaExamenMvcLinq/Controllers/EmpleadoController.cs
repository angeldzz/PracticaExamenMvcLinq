using Microsoft.AspNetCore.Mvc;
using PracticaExamenMvcLinq.Models;
using PracticaExamenMvcLinq.Repositories;

namespace PracticaExamenMvcLinq.Controllers
{
    public class EmpleadoController : Controller
    {
        RepositoryEmpleado repo;
        public EmpleadoController()
        {
            this.repo = new RepositoryEmpleado();
        }
        public IActionResult Index()
        {
            List<Empleado> empleados = this.repo.GetEmpleados();
            return View(empleados);
        }
        public IActionResult Details(int id)
        {
            Empleado empleado = this.repo.GetEmpleado(id);
            return View(empleado);
        }
        public IActionResult Update(int id)
        {
            Empleado empleado = this.repo.GetEmpleado(id);
            return View(empleado);
        }
        [HttpPost]
        public IActionResult Update(Empleado emp)
        {
            this.repo.UpdateEmpleado(emp);
            return RedirectToAction("Index");
        }
        public IActionResult Create()
        {
            ViewBag.Departamentos = this.repo.GetDepartamentos();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Empleado emp)
        {
            this.repo.CreateEmpleado(emp);
            return RedirectToAction("Index");
        }
        public IActionResult Buscador()
        {
            List<string> oficios = this.repo.GetOficios();
            ViewBag.Oficios = oficios;
            return View();
        }
        [HttpPost]
        public IActionResult Buscador(string oficio)
        {
            //Le vuelvo a pasar los oficios
            List<string> oficios = this.repo.GetOficios();
            ViewBag.Oficios = oficios;
            //Recogemos el resumen del oficio seleccionado
            EmpleadosResumenOficio resumen = this.repo.GetEmpleadosOficio(oficio);
            ViewBag.Oficio = oficio;
            return View(resumen);
        }
        public IActionResult Delete(int id)
        {
            this.repo.DeleteEmpleado(id);
            return RedirectToAction("Index");
        }
    }
}
