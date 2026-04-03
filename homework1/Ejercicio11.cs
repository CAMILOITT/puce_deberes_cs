// Ejercicio propuesto 4.1.3.11: Un programa que pida al usuario 4 números enteros y calcule (y muestre) cuál es el mayor de ellos. Nota: para calcular el mayor valor de un array, hay que comparar cada uno de los valores que tiene almacenados el array con el que hasta ese momento es el máximo provisional. El valor inicial de este máximo provisional no debería ser cero (porque el resultado sería incorrecto si todos los números son negativos), sino el primer elemento del array.

class Ejercicio11
{
  static void Main()
  {
    double[] listaNumeros = new double[4];
    int counter = 0;
    Console.WriteLine("Ingrese 4 números");

    while (counter < listaNumeros.Length)
    {
      Console.WriteLine($"Ingrese el numero {counter + 1}");
      int numero = int.Parse(Console.ReadLine() ?? "0");
      if (numero < 1)
      {
        Console.WriteLine($"El numero ingresado no es valido, debe de ser un numero positivo mayor a 0.");
        continue;
      }
      listaNumeros[counter] = numero;
      counter++;
    }

    double numeroMaximo = listaNumeros.Max();
    Console.WriteLine($"El numero máximo es: {numeroMaximo}");
  }
}