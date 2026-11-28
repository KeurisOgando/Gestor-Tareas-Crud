using System.Collections.Concurrent;

namespace GestorTareasWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.UseDefaultFiles();
            app.UseStaticFiles();

            var tareas = new List<TareaItem>();
            var siguienteId = 1;
            var candado = new object();

            app.MapGet("/api/tareas", () =>
            {
                lock (candado)
                {
                    return Results.Ok(tareas);
                }
            });

            app.MapPost("/api/tareas", (CrearTareaRequest entrada) =>
            {
                lock (candado)
                {
                    var nuevaTarea = new TareaItem(
                        siguienteId++,
                        entrada.Titulo ?? "",
                        entrada.Descripcion ?? "",
                        false
                    );
                    tareas.Add(nuevaTarea);
                    return Results.Created($"/api/tareas/{nuevaTarea.Id}", nuevaTarea);
                }
            });

            app.Run();
        }
    }

    public record CrearTareaRequest(string? Titulo, string? Descripcion);

    public record TareaItem(int Id, string Titulo, string Descripcion, bool Completada);
}