using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GestionEstudiantes.Models;
using GestionEstudiantes.Services;

namespace GestionEstudiantes.Pages.Estudiantes
{
    public class EditarModel : PageModel
    {
        private readonly EstudianteService _service;

        public EditarModel(EstudianteService service)
        {
            _service = service;
        }

        [BindProperty]
        public Estudiante Estudiante { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var estudiante =
                await _service.ObtenerPorIdAsync(id);

            if (estudiante == null)
            {
                return RedirectToPage("Index");
            }

            Estudiante = estudiante;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                await _service.ActualizarAsync(Estudiante);

                return RedirectToPage("Index");
            }
            catch
            {
                return Page();
            }
        }
    }
}