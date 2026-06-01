using CommunityToolkit.Mvvm.ComponentModel;
using smarTask.Negocio.Models;
using TareaModel = smarTask.Negocio.Models.Tarea;

namespace smarTask.ViewModels
{
    public partial class DetallesViewViewModel : ObservableObject
    {
        [ObservableProperty]
        private TareaModel tarea;

        public DetallesViewViewModel(TareaModel tarea)
        {
            Tarea = tarea;
        }

        public string Tipo => Tarea?.ObtenerTipo();

        public bool EsUrgente => Tarea?.EsUrgente() ?? false;
    }
}