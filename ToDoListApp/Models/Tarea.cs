using System;

namespace TodoListApp.Models
{
    public class Tarea
    {
        // Atributos estrictamente privados
        private Guid _id;
        private string _descripcion;
        private bool _estaCompletada;

        public Tarea()
        {
            _id = Guid.NewGuid();
            _descripcion = string.Empty;
            _estaCompletada = false;
        }

        // Propiedad con validación para el ID
        public Guid Id
        {
            get => _id;
            set
            {
                if (value == Guid.Empty)
                    throw new ArgumentException("El ID no puede ser un GUID vacío.");
                _id = value;
            }
        }

        // Propiedad con validación para la descripción
        public string Descripcion
        {
            get => _descripcion;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La descripción no puede estar vacía.");
                _descripcion = value;
            }
        }

        public bool EstaCompletada
        {
            get => _estaCompletada;
            set => _estaCompletada = value;
        }
    }
}