using System;
using System.Collections.Generic;
using System.Linq;
using TodoListApp.Models;
using TodoListApp.Services;

namespace TodoListApp.Logic
{
    public class GestorTareas
    {
        private List<Tarea> _tareas;
        private readonly RepositorioJson _repositorio;

        public GestorTareas()
        {
            _repositorio = new RepositorioJson();
            _tareas = _repositorio.Cargar();
        }

        public void AgregarTarea(string descripcion)
        {
            var nuevaTarea = new Tarea { Descripcion = descripcion };
            _tareas.Add(nuevaTarea);
            _repositorio.Guardar(_tareas);
        }

        public void EliminarTarea(Guid id)
        {
            _tareas.RemoveAll(t => t.Id == id);
            _repositorio.Guardar(_tareas);
        }

        public void AlternarEstado(Guid id)
        {
            var tarea = _tareas.FirstOrDefault(t => t.Id == id);
            if (tarea != null)
            {
                tarea.EstaCompletada = !tarea.EstaCompletada;
                _repositorio.Guardar(_tareas);
            }
        }

        public List<Tarea> ObtenerTodas() => _tareas;
        public int TotalTareas => _tareas.Count;
        public int TotalCompletadas => _tareas.Count(t => t.EstaCompletada);
    }
}