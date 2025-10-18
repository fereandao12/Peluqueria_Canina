using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Peluqueria_Canina.Models;

namespace Peluqueria_Canina.Controllers
{
    public class DueñoController : Controller
    {
        private readonly BdpeluCaninaContext _DBcontext;

        // Constructor para inyectar la Base de Datos
        public DueñoController(BdpeluCaninaContext context)
        {
            _DBcontext = context;
        }

        // GET: /Dueño/Index
        // Muestra la lista de todos los dueños
        public IActionResult Index()
        {
            // Incluimos la lista de Mascotas para poder ver cuántas tiene cada dueño
            List<Dueño> lista = _DBcontext.Dueños.Include(d => d.Mascota).ToList();
            return View(lista);
        }

        // GET: /Dueño/Crear
        // Muestra el formulario para crear un nuevo dueño
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // POST: /Dueño/Crear
        // Recibe los datos del formulario y los guarda en la BD
        [HttpPost]
        public IActionResult Crear(Dueño oDueño)
        {
            // Validamos si el DNI ya existe en la base de datos
            bool DniYaExiste = _DBcontext.Dueños.Any(d => d.Dni == oDueño.Dni);

            if (DniYaExiste)
            {
                ModelState.AddModelError("Dni", "Este DNI ya está registrado.");
            }

            // Si el modelo (incluyendo nuestra validación de DNI) es válido...
            if (ModelState.IsValid)
            {
                _DBcontext.Dueños.Add(oDueño);
                _DBcontext.SaveChanges();
                return RedirectToAction("Index");
            }

            // Si el modelo no es válido, volvemos a mostrar la vista de Crear con los errores
            return View(oDueño);
        }

        // GET: /Dueño/Editar/5
        // Muestra el formulario con los datos del dueño a editar
        [HttpGet]
        public IActionResult Editar(int idDuenio)
        {
            Dueño? dueño = _DBcontext.Dueños.Find(idDuenio);

            if (dueño == null)
            {
                return NotFound();
            }

            return View(dueño);
        }

        // POST: /Dueño/Editar
        // Recibe los datos actualizados y los guarda
        [HttpPost]
        public IActionResult Editar(Dueño oDueño)
        {
            // Validamos si el DNI modificado ya pertenece a OTRO dueño
            bool DniYaExiste = _DBcontext.Dueños.Any(d => d.Dni == oDueño.Dni && d.IdDuenio != oDueño.IdDuenio);

            if (DniYaExiste)
            {
                ModelState.AddModelError("Dni", "Este DNI ya está registrado para otro dueño.");
            }

            if (ModelState.IsValid)
            {
                _DBcontext.Dueños.Update(oDueño);
                _DBcontext.SaveChanges();
                return RedirectToAction("Index");
            }

            // Si hay errores, volvemos a la vista de edición
            return View(oDueño);
        }


        // GET: /Dueño/Eliminar/5
        // Muestra la página de confirmación de eliminación
        [HttpGet]
        public IActionResult Eliminar(int idDuenio)
        {
            // Buscamos al dueño e incluimos sus mascotas
            Dueño? dueño = _DBcontext.Dueños
                                    .Include(d => d.Mascota)
                                    .FirstOrDefault(d => d.IdDuenio == idDuenio);

            if (dueño == null)
            {
                return NotFound();
            }

            return View(dueño);
        }

        // POST: /Dueño/Eliminar
        // Ejecuta la eliminación
        [HttpPost]
        public IActionResult Eliminar(Dueño oDueño)
        {
            // Buscamos el dueño original, incluyendo sus mascotas
            Dueño? dueñoOriginal = _DBcontext.Dueños
                                            .Include(d => d.Mascota)
                                            .FirstOrDefault(d => d.IdDuenio == oDueño.IdDuenio);

            if (dueñoOriginal == null)
            {
                return NotFound();
            }

            // --- ¡VALIDACIÓN CRÍTICA! ---
            // Si el dueño tiene mascotas, no permitimos borrarlo
            // Borrarlo causaría un error de Foreign Key en la base de datos
            if (dueñoOriginal.Mascota.Count > 0)
            {
                ModelState.AddModelError(string.Empty, "No se puede eliminar un dueño que tiene mascotas registradas. Primero debe eliminar o reasignar las mascotas.");

                // Devolvemos la vista de confirmación con el mensaje de error
                return View(dueñoOriginal);
            }

            // Si no tiene mascotas, procedemos a eliminarlo
            _DBcontext.Dueños.Remove(dueñoOriginal);
            _DBcontext.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}