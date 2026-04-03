// Ejercicio propuesto 4.1.3.6: Un programa que pida 10 nombres y los memorice (pista: esta vez se trata de un array de "string"). Después deberá pedir que se teclee un nombre y dirá si se encuentra o no entre los 10 que se han tecleado antes. Volverá a pedir otro nombre y a decir si se encuentra entre ellos, y así sucesivamente hasta que se teclee "fin".


class Program
{
  static void Main()
  {
    int NumeroDeNombres = 10;
    string[] listaNombres = new string[NumeroDeNombres];
    int counter = 0;
    Console.WriteLine("Registre 10 nombres de usuario");
    // registro de los nombres de usuario
    while (counter < NumeroDeNombres)
    {
      Console.WriteLine($"Ingrese el nombre numero {counter + 1}");
      string nombre = Console.ReadLine() ?? "";
      if (nombre == "")
      {
        Console.WriteLine("El nombre debe contener al menos 1 o mas caracteres");
        continue;
      }
      listaNombres[counter] = nombre;
      counter++;
    }

    Console.WriteLine("Ahora vamos a buscar el nombre del usuario");
    // Buscar el nombre de usuario
    while (true)
    {
      Console.WriteLine("Ingrese el nombre a buscar");
      string nombre = Console.ReadLine() ?? "";
      if (nombre == "fin") break;

      int indexNombre = listaNombres.IndexOf(nombre);
      Console.WriteLine(indexNombre);
      if (indexNombre != -1) Console.WriteLine($"El nombre {nombre} se encuentra registrado");
      else Console.WriteLine($"El nombre {nombre} no se encuentra registrado");
    }

    Console.WriteLine("Fin del programa");
  }

}