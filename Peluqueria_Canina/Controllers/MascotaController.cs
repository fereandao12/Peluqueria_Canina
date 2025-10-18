using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Peluqueria_Canina.Models;
using Peluqueria_Canina.Models.ViewModels;

namespace Peluqueria_Canina.Controllers
{
   public class MascotaController : Controller
    {
        private readonly BdpeluCaninaContext _DBcontext;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MascotaController(BdpeluCaninaContext context, IWebHostEnvironment webHostEnvironment)
        {
            _DBcontext = context;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            List<Mascota> lista = _DBcontext.Mascotas.Include(d => d.oDuenio).ToList();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            // Simplemente devolvemos la vista con un ViewModel vacío
            return View(new MascotaVm());
        }

        [HttpPost]
        public IActionResult Crear(MascotaVm oMascotaVm, IFormFile ImagenFile)
        {
            if (!ModelState.IsValid)
            {
                Console.WriteLine("⚠️ ModelState inválido:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
                return View(oMascotaVm);
            }


            Dueño ? dueñoEncontrado = _DBcontext.Dueños.FirstOrDefault(d => d.Dni == oMascotaVm.DuenioDni);

            if(dueñoEncontrado == null)
            {
                ModelState.AddModelError("DuenioDni", "No se encontró un dueño con el DNI proporcionado.");
                return View(oMascotaVm);
            }

            string nombreImagen = null;
            if(ImagenFile != null)
            {
                // 1. Obtener la ruta de la carpeta "wwwroot/imagenes"
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                string carpetaImagenes = Path.Combine(wwwRootPath, "img");

                // 2. Crear la carpeta si no existe
                if (!Directory.Exists(carpetaImagenes))
                {
                    Directory.CreateDirectory(carpetaImagenes);
                }

                // 3. Crear un nombre de archivo único para evitar sobreescribir
                nombreImagen = Guid.NewGuid().ToString() + Path.GetExtension(ImagenFile.FileName);
                string rutaFinal = Path.Combine(carpetaImagenes, nombreImagen);

                // 4. Guardar el archivo en el servidor
                using (var fileStream = new FileStream(rutaFinal, FileMode.Create))
                {
                    ImagenFile.CopyTo(fileStream);
                }
            }

            Mascota nuevaMascota = new Mascota
            {
                    NombreMascota = oMascotaVm.NombreMascota,
                    Raza = oMascotaVm.Raza,
                    Color = oMascotaVm.Color,
                    Alergico = oMascotaVm.Alergico,
                    AtencionEspecial = oMascotaVm.AtencionEspecial,
                    Observaciones = oMascotaVm.Observaciones,
                    IdDuenio = dueñoEncontrado.IdDuenio, // Asignamos el Id del dueño encontrado
                    Imagen = nombreImagen // Puede ser null si no se subió ninguna imagen
            };
            _DBcontext.Mascotas.Add(nuevaMascota);
            _DBcontext.SaveChanges();
              
            return RedirectToAction("Index","Mascota");
        }

        [HttpGet]
        public IActionResult Editar(int idMascota)
        {
            // 1️⃣ Buscar la mascota en la BD con su dueño asociado
            var mascota = _DBcontext.Mascotas
                .Include(m => m.oDuenio)
                .FirstOrDefault(m => m.IdMascota == idMascota);

            if (mascota == null)
            {
                return NotFound("No se encontró la mascota especificada.");
            }

            // 2️⃣ Crear y llenar el ViewModel con los datos actuales
            var vm = new MascotaVm
            {
                IdMascota = mascota.IdMascota,
                NombreMascota = mascota.NombreMascota,
                Raza = mascota.Raza,
                Color = mascota.Color,
                Alergico = mascota.Alergico,
                AtencionEspecial = mascota.AtencionEspecial,
                Observaciones = mascota.Observaciones,
                DuenioDni = mascota.oDuenio?.Dni, // traer el DNI
                ImagenActual = mascota.Imagen
            };

            // 3️⃣ Enviar el ViewModel a la vista
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Editar(MascotaVm vm, IFormFile? ImagenFile)
        {
            // 1️⃣ Validar modelo
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            // 2️⃣ Buscar la mascota en la base de datos
            var mascota = _DBcontext.Mascotas.FirstOrDefault(m => m.IdMascota == vm.IdMascota);
            if (mascota == null)
            {
                return NotFound("No se encontró la mascota a editar.");
            }

            // 3️⃣ Buscar al dueño por DNI
            var duenio = _DBcontext.Dueños.FirstOrDefault(d => d.Dni == vm.DuenioDni);
            if (duenio == null)
            {
                ModelState.AddModelError("DuenioDni", "El DNI del dueño no existe en el sistema.");
                return View(vm);
            }

            // 4️⃣ Procesar la imagen si se subió una nueva
            if (ImagenFile != null && ImagenFile.Length > 0)
            {
                try
                {
                    string carpetaImagenes = Path.Combine(_webHostEnvironment.WebRootPath, "img");
                    Directory.CreateDirectory(carpetaImagenes);

                    string nombreImagen = Guid.NewGuid().ToString() + Path.GetExtension(ImagenFile.FileName);
                    string rutaFinal = Path.Combine(carpetaImagenes, nombreImagen);

                    using (var stream = new FileStream(rutaFinal, FileMode.Create))
                    {
                        ImagenFile.CopyTo(stream);
                    }

                    // Eliminar la imagen anterior (si existía)
                    if (!string.IsNullOrEmpty(mascota.Imagen))
                    {
                        string rutaAnterior = Path.Combine(carpetaImagenes, mascota.Imagen);
                        if (System.IO.File.Exists(rutaAnterior))
                        {
                            System.IO.File.Delete(rutaAnterior);
                        }
                    }

                    mascota.Imagen = nombreImagen;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al guardar la imagen: " + ex.Message);
                    return View(vm);
                }
            }

            // 5️⃣ Actualizar los datos del modelo
            mascota.NombreMascota = vm.NombreMascota;
            mascota.Raza = vm.Raza;
            mascota.Color = vm.Color;
            mascota.Alergico = vm.Alergico;
            mascota.AtencionEspecial = vm.AtencionEspecial;
            mascota.Observaciones = vm.Observaciones;
            mascota.IdDuenio = duenio.IdDuenio;

            // 6️⃣ Guardar cambios en la base de datos
            try
            {
                _DBcontext.Update(mascota);
                _DBcontext.SaveChanges();
                TempData["Mensaje"] = "✅ Mascota actualizada correctamente.";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al guardar los cambios: " + ex.Message);
                return View(vm);
            }

            // 7️⃣ Redirigir al índice
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Eliminar(int idMascota)
        {
            // Buscamos la mascota que se quiere eliminar
            Mascota? mascota = _DBcontext.Mascotas
                                    .Include(m => m.oDuenio) // Incluimos al dueño para mostrar sus datos
                                    .FirstOrDefault(m => m.IdMascota == idMascota);

            if (mascota == null)
            {
                return NotFound();
            }

            // Enviamos la mascota a la vista de confirmación
            return View(mascota);
        }

        [HttpPost]
        public IActionResult Eliminar(Mascota oMascota)
        {
            // Buscamos el registro original en la base de datos
            Mascota? mascotaOriginal = _DBcontext.Mascotas.Find(oMascota.IdMascota);

            if (mascotaOriginal == null)
            {
                return NotFound();
            }

            // --- Lógica para borrar la imagen ---
            if (!string.IsNullOrEmpty(mascotaOriginal.Imagen))
            {
                try
                {
                    string wwwRootPath = _webHostEnvironment.WebRootPath;
                    string carpetaImagenes = Path.Combine(wwwRootPath, "img");
                    string rutaImagen = Path.Combine(carpetaImagenes, mascotaOriginal.Imagen);

                    // Verificamos si el archivo existe antes de intentar borrarlo
                    if (System.IO.File.Exists(rutaImagen))
                    {
                        System.IO.File.Delete(rutaImagen);
                    }
                }
                catch (Exception ex)
                {
                    // Opcional: Registrar el error si no se pudo borrar la imagen
                    // (Pero no detenemos la eliminación del registro de la BD)
                    Console.WriteLine($"Error al eliminar imagen: {ex.Message}");
                }
            }
            // --- Fin de la lógica de imagen ---

            // Eliminamos el registro de la mascota de la base de datos
            _DBcontext.Mascotas.Remove(mascotaOriginal);
            _DBcontext.SaveChanges();

            return RedirectToAction("Index");
        }

    }

}
