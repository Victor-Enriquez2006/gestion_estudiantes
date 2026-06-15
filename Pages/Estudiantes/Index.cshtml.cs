using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using GestionEstudiantes.Models;
using GestionEstudiantes.Services;

namespace GestionEstudiantes.Pages.Estudiantes
{
    public class IndexModel : PageModel
    {
        [BindProperty]
public string? NombreBusqueda { get; set; }

[BindProperty]
public int? EdadMin { get; set; }

[BindProperty]
public int? EdadMax { get; set; }

[BindProperty]
public double? PromedioMin { get; set; }
        private readonly EstudianteService _service;

        public IndexModel(EstudianteService service)
        {
            _service = service;
        }

        public List<Estudiante> Estudiantes { get; set; } = new();

        public EstadisticasEstudiantes? Estadisticas { get; set; }

        [BindProperty]
        public Estudiante NuevoEstudiante { get; set; } = new();

        public string? MensajeExito { get; set; }

        public string? MensajeError { get; set; }

        public async Task OnGetAsync()
        {
            await CargarDatosAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                await _service.AgregarAsync(NuevoEstudiante);

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                MensajeError = ex.Message;

                await CargarDatosAsync();

                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                await _service.EliminarAsync(id);

                return RedirectToPage();
            }
            catch (Exception ex)
            {
                MensajeError = ex.Message;

                await CargarDatosAsync();

                return Page();
            }
        }
        public async Task<IActionResult> OnPostBuscarAsync()
{
    Estudiantes = await _service.BuscarAsync(
        NombreBusqueda,
        EdadMin,
        EdadMax,
        PromedioMin);

    Estadisticas = await _service.ObtenerEstadisticasAsync();

    return Page();
}
public async Task<IActionResult> OnPostLimpiarAsync()
{
    NombreBusqueda = null;
    EdadMin = null;
    EdadMax = null;
    PromedioMin = null;

    await CargarDatosAsync();

    return Page();
}

        private async Task CargarDatosAsync()
        {
            Estudiantes = await _service.ObtenerTodosAsync();
            Estadisticas = await _service.ObtenerEstadisticasAsync();
        }
    }
}