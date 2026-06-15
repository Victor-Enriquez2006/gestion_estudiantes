using GestionEstudiantes.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Registrar módulo de estudiantes
builder.Services.AddEstudiantesModule();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

// Crear carpeta Data si no existe
var dataPath = Path.Combine(
    app.Environment.ContentRootPath,
    "Data");

if (!Directory.Exists(dataPath))
{
    Directory.CreateDirectory(dataPath);
}

app.Run();