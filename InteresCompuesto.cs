namespace APPRECURSIVA
{
    public class InteresCompuesto
    {
        public double Calcular(double capital, double tasa, int anios)
        {
            if (anios == 0)
                return capital;

            return Calcular(capital, tasa, anios - 1) * (1 + tasa / 100);
        }
    }
}