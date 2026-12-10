using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InteresSimple.Maui.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _montoDeInicio;

        [ObservableProperty]
        private string _tasaDeInteres;

        [ObservableProperty]
        private string _duracionAños;

        [ObservableProperty]
        public string _interesGenerado;

        [ObservableProperty]
        public string _importeTotalPagado;

        public MainViewModel()
        {
            Limpiar();
        }

        [RelayCommand]
        public void Calcular()
        {
            decimal montoDeInicio;
            decimal tasaDeInteres;
            decimal duracionAños;

            bool montoDeInicioEsValido = decimal.TryParse(MontoDeInicio, out montoDeInicio);
            bool tasaDeInteresEsValida = decimal.TryParse(TasaDeInteres, out tasaDeInteres);
            bool duracionAñosEsValido = decimal.TryParse(DuracionAños, out duracionAños);

            if (montoDeInicioEsValido && tasaDeInteresEsValida && duracionAñosEsValido)
            {
                decimal interes = CalculadoraInteresSimple.CalcularInteresDelPeriodo(montoDeInicio, tasaDeInteres, duracionAños);
                decimal total = CalculadoraInteresSimple.CalcularImporteTotalPagado(montoDeInicio, tasaDeInteres, duracionAños);

                InteresGenerado = interes.ToString("C2");
                ImporteTotalPagado = total.ToString("C2");
            }
        }

        [RelayCommand]
        public void Limpiar()
        {
            MontoDeInicio = string.Empty;
            TasaDeInteres = string.Empty;
            DuracionAños = string.Empty;
            InteresGenerado = string.Empty;
            ImporteTotalPagado = string.Empty;
        }
    }
}
