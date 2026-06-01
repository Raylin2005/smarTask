using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using smarTask.Datos;
using smarTask.Negocio.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace smarTask.ViewModels
{
    public partial class InicioViewViewModel : ObservableObject
    {
        private readonly TareaDAO _dao;

        public ObservableCollection<Tarea> Tareas { get; set; }

        public InicioViewViewModel()
        {
            _dao = new TareaDAO();

            Tareas = new ObservableCollection<Tarea>();

            CargarTareas();
        }

        // =========================
        // CARGAR DATOS
        // =========================
        public void CargarTareas()
        {
            Tareas.Clear();

            var lista = _dao.ObtenerTodas();

            foreach (var t in lista)
            {
                Tareas.Add(t);
            }
        }

        // =========================
        // REFRESCAR
        // =========================
        [RelayCommand]
        public void Refrescar()
        {
            CargarTareas();
        }
    }
}