using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculos
{
    /// <summary>
    /// Implementa operações de conversão.
    /// </summary>
    internal static class Conversoes
    {
        /// <summary>
        /// Tipo de conversão de Temperatura a executar.
        /// </summary>
        public enum ConversaoTemperatura
        {
            Nulo = 0,
            CelciusFahrenheit,
            FahrenheitCelcius
        }
        
        /// <summary>
        /// Tipo de conversão de distâncias.
        /// </summary>
        public enum ConversaoDistancias
        { 
            Nulo = 0,
            MetrosMilhas,
            MilhasMetros
        }


        /// <summary>
        /// Conversão de Temperaturas.
        /// </summary>
        /// <param name="conversao">A conversão e efetuar.</param>
        /// <param name="temperatura">A temperatura a a converter.</param>
        /// <returns>Retorna o resultado da conversão.</returns>
        public static double ConverterTemperatura(ConversaoTemperatura conversao, double temperatura)
        {
            if (conversao == ConversaoTemperatura.CelciusFahrenheit)
            {
                return (temperatura * 1.8000 + 32);
            }
            else if (conversao == ConversaoTemperatura.FahrenheitCelcius)
            {
                return ((temperatura - 32) / 1.8000);
            }

            return -1;
        }

        /// <summary>
        /// Conversão de distâncias.
        /// </summary>
        /// <param name="conversao">A convesão a efetuar.</param>
        /// <param name="distancia">A distância a converter.</param>
        /// <returns>O resultaldo da conversão da distância.</returns>
        public static double ConverterDistancias(ConversaoDistancias conversao, double distancia)
        {
            if (conversao == ConversaoDistancias.MetrosMilhas)
            {
                return distancia * 0.0006213712;
            }
            else if (conversao == ConversaoDistancias.MilhasMetros)
            {
                return distancia * 1609.344;
            }

            return -1;
        }

    }
}
