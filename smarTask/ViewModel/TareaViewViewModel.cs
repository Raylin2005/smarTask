using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using smarTask.Datos;
using smarTask.Negocio.Models;
using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace smarTask.ViewModels
{
    public partial class TareaViewViewModel : ObservableObject
    {
        private readonly TareaDAO _dao;

        public TareaViewViewModel()
        {
            _dao = new TareaDAO();
        }

        [ObservableProperty]
        private string _nombre;

        [ObservableProperty]
        private string _descripcion;

        [ObservableProperty]
        private DateTime _fecha = DateTime.Now;

        [ObservableProperty]
        private string _prioridad;

        [ObservableProperty]
        private bool _esRecurrente;

        [ObservableProperty]
        private int _frecuenciaDias;

        [RelayCommand]
        public void Guardar()
        {
            if (string.IsNullOrWhiteSpace(Nombre))
                return;

            Tarea tarea;

            if (EsRecurrente)
            {
                tarea = new TareaRecurrente(
                    0,
                    Nombre,
                    Descripcion,
                    Fecha,
                    Prioridad,
                    FrecuenciaDias
                );
            }
            else
            {
                tarea = new TareaNormal(
                    0,
                    Nombre,
                    Descripcion,
                    Fecha,
                    Prioridad
                );
            }

            _dao.Insertar(tarea);

            Limpiar();
        }

        private void Limpiar()
        {
            Nombre = "";
            Descripcion = "";
            Fecha = DateTime.Now;
            Prioridad = "";
            EsRecurrente = false;
            FrecuenciaDias = 0;
        }
    }
}