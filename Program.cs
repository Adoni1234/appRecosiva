using System;
using APPRECURSIVA;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== INTERÉS COMPUESTO =====");

        Console.Write("Capital inicial: ");
        double capital = Convert.ToDouble(Console.ReadLine());

        Console.Write("Tasa (%): ");
        double tasaInteres = Convert.ToDouble(Console.ReadLine());

        Console.Write("Años: ");
        int aniosInteres = Convert.ToInt32(Console.ReadLine());

        InteresCompuesto interes = new InteresCompuesto();

        double montoFinal = interes.Calcular(
            capital,
            tasaInteres,
            aniosInteres);

        Console.WriteLine($"Monto acumulado: {montoFinal:F2}");

        Console.WriteLine("\n===== DEPRECIACIÓN =====");

        Console.Write("Valor inicial del activo: ");
        double valor = Convert.ToDouble(Console.ReadLine());

        Console.Write("Tasa de depreciación (%): ");
        double tasaDep = Convert.ToDouble(Console.ReadLine());

        Console.Write("Años: ");
        int aniosDep = Convert.ToInt32(Console.ReadLine());

        Depreciacion depreciacion = new Depreciacion();

        double valorFinal = depreciacion.Calcular(
            valor,
            tasaDep,
            aniosDep);

        Console.WriteLine($"Valor residual: {valorFinal:F2}");
    }
}