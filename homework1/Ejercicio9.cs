// Ejercicio propuesto 4.1.3.9: Un programa que reserve espacio para dos vectores de 3 componentes, pida al usuario sus valores y calcule la suma de ambos vectores (su primera componente será x1+y1, la segunda será x2+y2 y así sucesivamente).

class Ejercicio9
{
  static void Main()
  {
    double[] nuevoVector = new double[3];
    // suma de vectores
    // primer vector
    Console.WriteLine("Ingrese los valores del primer Vector");
    double[] vector1 = crearVector();

    // segundo vector
    Console.WriteLine("Ingrese los valores del segundo Vector");
    double[] vector2 = crearVector();

    // suma de vectores
    for (int i = 0; i < 3; i++) nuevoVector[i] = vector1[i] + vector2[i];
    Console.WriteLine($"El valor de la suma de los dos vectores es: [{nuevoVector[0]},{nuevoVector[1]},{nuevoVector[2]}]");
  }

  static double[] crearVector()
  {
    double[] vector = new double[3];
    for (int i = 0; i < 3; i++)
    {
      Console.WriteLine($"Ingrese el valor numero {i + 1}");
      double valor = double.Parse(Console.ReadLine() ?? "0");
      vector[i] = valor;
    }
    return vector;
  }
}