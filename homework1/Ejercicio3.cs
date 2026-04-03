// Ejercicio propuesto 4.1.3.3: Un programa que pida al usuario 10 reales de doble precisión, calcule su media y luego muestre los que están por encima de la media.

class Ejercicio3
{
  static void Main()
  {
    double[] numerosReales = new double[10];
    double sumaReales = 0;

    Console.WriteLine("Calculadora de media, y muestra de los numero por encima de la media");
    Console.WriteLine("Ingrese 10 números reales:");

    for (int i = 0; i < numerosReales.Length; i++)
    {
      Console.WriteLine($"Número {i + 1}:");
      numerosReales[i] = double.Parse(Console.ReadLine() ?? "0");
      sumaReales += numerosReales[i];
    }

    double mediaReales = sumaReales / numerosReales.Length;

    Console.WriteLine($"La media de los números reales ingresados es: {mediaReales}");
    Console.WriteLine("Los números reales que están por encima de la media son:");

    foreach (double numero in numerosReales)
      if (numero > mediaReales) Console.WriteLine(numero);
    Console.WriteLine("Fin del programa");

  }
}