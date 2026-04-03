// Ejercicio propuesto 4.1.3.8: Un programa que reserve espacio para un vector de 3 componentes, pida al usuario valores para dichas componentes (por ejemplo [2, -5, 7]) y muestre su módulo (raíz cuadrada de la suma de sus componentes al cuadrado).


class Ejercicio8
{
  static void Main()
  {
    double EXPONENTE = 2;
    double[] vector = new double[3];
    double sumaTotal = 0;

    Console.WriteLine("Calculadora del modulo");
    Console.WriteLine("Ingrese los tres vectores");

    for (int i = 0; i < vector.Length; i++)
    {
      Console.WriteLine($"Ingrese el vector numero {i + 1}");
      double valor = double.Parse(Console.ReadLine() ?? "0");
      vector[i] = valor;
      sumaTotal += Math.Pow(valor, EXPONENTE);
    }

    double modulo = Math.Sqrt(sumaTotal);

    Console.WriteLine($"El valor del modulo del vector [{vector[0]},{vector[1]},{vector[2]}] es: {modulo}");
  }
}