using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TodoListApp.Models;

namespace TodoListApp.Services
{
    public class RepositorioJson
    {
        private readonly string _rutaArchivo = "tareas.json";

        public void Guardar(List<Tarea> tareas)
        {
            string json = JsonSerializer.Serialize(tareas, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_rutaArchivo, json);
        }

        public List<Tarea> Cargar()
        {
            if (!File.Exists(_rutaArchivo)) return new List<Tarea>();
            string json = File.ReadAllText(_rutaArchivo);
            return JsonSerializer.Deserialize<List<Tarea>>(json) ?? new List<Tarea>();
        }
    }
}