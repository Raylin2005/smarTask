using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using smarTask.ViewModel;

namespace smarTask.Views
{
    /// <summary>
    /// Interaction logic for EntrarView.xaml
    /// </summary>
    public partial class EntrarView : Window
    {
        public EntrarView()
        {
            InitializeComponent();

            var vm = new EntrarViewViewModel();

            vm.SolicitarEntrar += () =>
            {
                new InicioView().Show();
                this.Close();
            };

            vm.SolicitarCerrar += () =>
            {
               this.Close();
            };
            DataContext = vm;
        }
    }
}
