// Ejercicio propuesto 4.1.3.7: Un programa que prepare espacio para guardar un máximo de 100 nombres. El usuario deberá ir introduciendo un nombre cada vez, hasta que se pulse Intro sin teclear nada, momento en el que dejarán de pedirse más nombres y se mostrará en pantalla la lista de los nombres que se han introducido.

class Ejercicio7
{
  static void Main()
  {
    int NumeroDeNombres = 100;
    string[] listaNombres = new string[NumeroDeNombres];
    int counter = 0;

    Console.WriteLine("Registre nombres de usuario, pulse enter sin escribir nada para finalizar el registro");

    while (counter < NumeroDeNombres)
    {
      Console.WriteLine($"Ingrese el nombre numero {counter + 1}");

      string nombre = Console.ReadLine() ?? "";

      if (nombre == "")
      {
        Console.WriteLine("Fin del registro de nombres");
        break;
      }

      listaNombres[counter] = nombre;
      counter++;
    }

    Console.WriteLine("Los nombres registrados son:");

    for (int i = 0; i < counter; i++) Console.WriteLine(listaNombres[i]);

    Console.WriteLine("Fin del programa");
  }
}