using System;

namespace smarTask.Negocio.Models
{
    public class TareaRecurrente : Tarea
    {
        public int FrecuenciaDias { get; set; }

        public TareaRecurrente(int id, string nombre, string descripcion, DateTime fecha, string prioridad, int frecuenciaDias)
            : base(id, nombre, descripcion, fecha, prioridad)
        {
            FrecuenciaDias = frecuenciaDias;
        }

        public override string ObtenerTipo()
        {
            return "Recurrente";
        }

        public DateTime CalcularSiguiente()
        {
            return Fecha.AddDays(FrecuenciaDias);
        }

        public override bool EsUrgente()
        {
            return CalcularSiguiente().Date <= DateTime.Today.AddDays(1);
        }
    }
}