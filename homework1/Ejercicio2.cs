// Ejercicio propuesto 4.1.3.2: Crea un programa que pregunte al usuario cuántos números enteros va a introducir (por ejemplo, 10), le pida todos esos números, los guarde en un array y finalmente calcule y muestre la media de esos números.

class Ejercicio2
{
  static void Main()
  {
    int sumaTotal = 0;

    Console.WriteLine("Ejercicio 2");

    Console.WriteLine("¿Cuántos números enteros va a introducir?");
    int cantidadNumeros = int.Parse(Console.ReadLine() ?? "0");

    Console.WriteLine($"Ingrese {cantidadNumeros} números enteros:");
    int[] numeros = new int[cantidadNumeros];

    for (int i = 0; i < cantidadNumeros; i++)
    {
      Console.WriteLine($"Número {i + 1}:");
      numeros[i] = int.Parse(Console.ReadLine() ?? "0");
      sumaTotal += numeros[i];
    }

    double media = sumaTotal / cantidadNumeros;
    Console.WriteLine($"La media de los números ingresados es: {media}");
    Console.WriteLine("Fin del programa");
  }
}