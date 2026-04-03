// Ejercicio propuesto 4.1.3.10: Un programa que reserve espacio para dos vectores de 3 componentes, pida al usuario sus valores y calcule su producto escalar (x1•y1+ x2•y2+x3•y3).

class Ejercicio10
{
  static void Main()
  {
    double vectorEscalar = 0;
    Console.WriteLine("Calculadora de producto escalar");
    Console.WriteLine("Crea el vector 1");
    double[] vector1 = crearVector();
    Console.WriteLine("Crea el vector 2");
    double[] vector2 = crearVector();

    for (int i = 0; i < 3; i++) vectorEscalar += vector1[i] * vector2[i];
    Console.WriteLine($"El resultado del calculo es: {vectorEscalar}");
  }
  static double[] crearVector()
  {
    double[] vector = new double[3];
    Console.WriteLine("Ingrese los valores del primer Vector");
    for (int i = 0; i < 3; i++)
    {
      Console.WriteLine($"Ingrese el valor numero {i + 1}");
      double valor = double.Parse(Console.ReadLine() ?? "0");
      vector[i] = valor;
    }
    return vector;
  }
}