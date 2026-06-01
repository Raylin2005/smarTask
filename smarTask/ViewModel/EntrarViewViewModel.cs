using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace smarTask.ViewModel
{
    public partial class EntrarViewViewModel : ObservableObject
    {
        public event Action? SolicitarEntrar;

        [RelayCommand]
        private void Entrar()
        {
            SolicitarEntrar?.Invoke();
        }

        public event Action? SolicitarCerrar;

        [RelayCommand]
        private void Cerrar()
        {
            SolicitarCerrar?.Invoke();
        }
    }
}
