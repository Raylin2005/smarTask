using System;

namespace smarTask.Negocio.Models
{
    public abstract class Tarea
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string Prioridad { get; set; }

        public Tarea(int id, string nombre, string descripcion, DateTime fecha, string prioridad)
        {
            Id = id;
            Nombre = nombre;
            Descripcion = descripcion;
            Fecha = fecha;
            Prioridad = prioridad;
        }

        public abstract string ObtenerTipo();

        public virtual bool EsUrgente()
        {
            return Fecha.Date <= DateTime.Today.AddDays(1);
        }
    }
}