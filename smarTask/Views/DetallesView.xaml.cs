using System.Windows;
using smarTask.Negocio.Models;
using smarTask.ViewModels;

namespace smarTask.Views
{
    public partial class DetallesView : Window
    {
        public DetallesView(Tarea tarea)
        {
            InitializeComponent();

            DataContext = new DetallesViewViewModel(tarea);
        }
    }
}