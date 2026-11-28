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

            app.MapPut("/api/tareas/{id:int}", (int id, ActualizarTareaRequest entrada) =>
            {
                lock (candado)
                {
                    var indice = tareas.FindIndex(t => t.Id == id);
                    if (indice == -1)
                    {
                        return Results.NotFound(new { mensaje = $"No se encontró la tarea con id {id}." });
                    }

                    var actual = tareas[indice];
                    var tareaActualizada = actual with
                    {
                        Titulo = string.IsNullOrWhiteSpace(entrada.Titulo) ? actual.Titulo : entrada.Titulo.Trim(),
                        Descripcion = entrada.Descripcion is null ? actual.Descripcion : entrada.Descripcion.Trim(),
                        Completada = entrada.Completada ?? actual.Completada
                    };

                    tareas[indice] = tareaActualizada;
                    return Results.Ok(tareaActualizada);
                }
            });

            app.MapDelete("/api/tareas/{id:int}", (int id) =>
            {
                lock (candado)
                {
                    var indice = tareas.FindIndex(t => t.Id == id);
                    if (indice == -1)
                    {
                        return Results.NotFound(new { mensaje = $"No se encontró la tarea con id {id}." });
                    }

                    tareas.RemoveAt(indice);
                    return Results.Ok(new { mensaje = $"Tarea #{id} eliminada." });
                }
            });

            app.Run();
        }
    }

    public record CrearTareaRequest(string? Titulo, string? Descripcion);

    public record ActualizarTareaRequest(string? Titulo, string? Descripcion, bool? Completada);

    public record TareaItem(int Id, string Titulo, string Descripcion, bool Completada);
}