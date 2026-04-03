// Ejercicio propuesto 4.1.3.1: Crea un programa que pida al usuario 6 números enteros cortos y
// luego los muestre en orden inverso

class Ejercicio1
{
  static void Main(string[] args)
  {
    int[] longitudNumber = new int[6];

    Console.WriteLine("Programa que ordena los números ingresados descendente");
    Console.WriteLine("Ingrese 6 números enteros:");

    for (int i = 0; i < 6; i++)
    {
      Console.WriteLine($"Número {i + 1}:");
      longitudNumber[i] = int.Parse(Console.ReadLine() ?? "0");
    }

    Array.Reverse(longitudNumber);
    Console.WriteLine("Los numeros ingresados al reves es ");
    for (int i = 0; i < 6; i++) Console.WriteLine(longitudNumber[i]);
    Console.WriteLine("Fin del programa");
  }
}