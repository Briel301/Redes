using Microsoft.AspNetCore.Mvc;
using Redes.Data;
using Redes.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace Redes.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly AppDBContext _appDbContext;
        public EmpleadoController(AppDBContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Empleado> lista = await _appDbContext.empleados.ToListAsync();
            return View(lista);
        }
        public IActionResult Nuevo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Empleado empleado)
        {
            await _appDbContext.empleados.AddAsync(empleado);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
        public async Task<IActionResult> Editar(int Id)
        {
            Empleado empleado = await _appDbContext.empleados.FirstAsync(e => e.IdEmpleado == Id);
            return View(empleado);
        }
        [HttpPost]
        public async Task<IActionResult> Editar(Empleado empleado)
        {
            _appDbContext.empleados.Update(empleado);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        public async Task<IActionResult> Eliminar(int Id)
        {
            Empleado empleado = await _appDbContext.empleados.FirstAsync(e => e.IdEmpleado == Id);

            _appDbContext.empleados.Remove(empleado);
            await _appDbContext.SaveChangesAsync();
            return RedirectToAction(nameof(Lista)
                );
        }
    }
}
