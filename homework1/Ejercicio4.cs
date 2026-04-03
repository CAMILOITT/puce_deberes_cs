
// // Ejercicio propuesto 4.1.3.4: Un programa que almacene en una tabla el número de días que tiene cada mes (de un año no bisiesto), pida al usuario que le indique un mes (ej. 2 para febrero) y un día (ej. el día 15) y diga qué número de día es dentro del año (por ejemplo, el 15 de febrero sería el día número 46, el 31 de diciembre sería el día 365).
class Ejercicio4
{
  static void Main()
  {
    string[] MESES = { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" };
    int[] DIAS_MESES = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
    int numeroMes = 0;
    int numeroDia = 0;
    int totalDias = 0;

    Console.WriteLine("Contador de dias del mes.");

    while (numeroMes > MESES.Length || numeroMes < 1)
    {
      Console.WriteLine("Ingrese un mes (1 si es Enero, 12 si es Diciembre)");
      numeroMes = int.Parse(Console.ReadLine() ?? "0");
      if (numeroMes > MESES.Length || numeroMes < 1) Console.WriteLine("El valor ingresado es incorrecto, debe ser un valor de 1 a 12");
    }

    while (numeroDia > DIAS_MESES[numeroMes - 1] || numeroDia < 1)
    {
      Console.WriteLine($"Ingrese el numero del dia (1 hasta {DIAS_MESES[numeroMes - 1]})");
      numeroDia = int.Parse(Console.ReadLine() ?? "0");
      if (numeroDia > DIAS_MESES[numeroMes - 1] || numeroDia < 1) Console.WriteLine("El valor ingresado es incorrecto, debe ser un valor de 1 a 12");
    }

    for (int i = 0; i < numeroMes - 1; i++) totalDias += DIAS_MESES[i];
    totalDias += numeroDia;
    Console.WriteLine($"El dia {numeroDia} de {MESES[numeroMes - 1]} seria el dia numero {totalDias}");

    Console.WriteLine("Fin del programa");

  }
}