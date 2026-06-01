using smarTask.ViewModel;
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
using smarTask.ViewModels;

namespace smarTask.Views
{
    /// <summary>
    /// Interaction logic for TareaView.xaml
    /// </summary>
    public partial class TareaView : Window
    {
        public TareaView()
        {
            InitializeComponent();

            DataContext = new TareaViewViewModel();
        }
        
    }
}
