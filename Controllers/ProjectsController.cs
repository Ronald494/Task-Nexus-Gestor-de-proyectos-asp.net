using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using TaskNexus.Data;
using TaskNexus.Models;

namespace TaskNexus.Controllers
{
    public class ProjectsController : Controller
    {
        private readonly ApplicationDbContext _context;

        //El sistema inyecta el contexto automaticamente aqui
        public ProjectsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var project = await _context.Projects.ToListAsync();
            return View(project);
        }

        //accion para mostrar el formulario de creacion (GET)
        public IActionResult Create() => View();

        //Accion para procesar los datos (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]//Seguridad contra ataques CSRF
        public async Task<IActionResult> Create(Project project)
        {
            if (ModelState.IsValid)//Valida las data annotations del modelo
            {
                _context.Add(project);//prepara la insercion
                await _context.SaveChangesAsync();//ejecuta el sql en la BD
                TempData["SuccesMessage"] = "Project saved";
                return RedirectToAction(nameof(Index));
            }
            return View(project);//Si hay error, devuelve el formulario con avisos
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var project = await _context.Projects.FindAsync(id);
            if (project == null) return NotFound();

            return View(project);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProjectId,Name,Priority,Status,DateUnique")] Project project)
        {
            if (id != project.ProjectId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(project); //Cambia el estado del objeto a modificado
                    await _context.SaveChangesAsync();//Ejecuta el UPDATE en SQL
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Projects.Any(e => e.ProjectId == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(project);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project != null)
            {
                _context.Projects.Remove(project); //marca el registro para borrar
                await _context.SaveChangesAsync(); //ejecuta el delete en sql
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
