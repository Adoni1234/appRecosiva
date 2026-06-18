using System;

namespace APPRECURSIVA
{
    public class Depreciacion
    {
        public double Calcular(double valorInicial, double tasa, int anios)
        {
            if (anios < 0)
                throw new ArgumentException("Los años no pueden ser negativos.");

            if (anios == 0)
                return valorInicial;

            return Calcular(valorInicial, tasa, anios - 1) * (1 - tasa / 100);
        }
    }
}