using System;
using System.Collections.Generic;
using System.Text;

namespace InteresSimple.Maui.Models
{
    static class CalculadoraInteresSimple
    {
        public static decimal CalcularInteresDelPeriodo(decimal montoDeInicio, decimal tasaDeInteres, decimal duracionAños)
        {
            return (montoDeInicio * tasaDeInteres * duracionAños)/100;
        }

        public static decimal CalcularImporteTotalPagado(decimal montoDeInicio, decimal tasaDeInteres, decimal duracionAños)
        {
            decimal interes = CalcularInteresDelPeriodo(montoDeInicio, tasaDeInteres, duracionAños);
            return montoDeInicio + interes;
        }

    }
}
