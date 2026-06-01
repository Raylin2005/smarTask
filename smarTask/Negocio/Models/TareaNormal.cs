using System;

namespace smarTask.Negocio.Models
{
    public class TareaNormal : Tarea
    {
        public TareaNormal(int id, string nombre, string descripcion, DateTime fecha, string prioridad)
            : base(id, nombre, descripcion, fecha, prioridad)
        {
        }

        public override string ObtenerTipo()
        {
            return "Normal";
        }
    }
}