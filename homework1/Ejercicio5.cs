// Ejercicio propuesto 4.1.3.5: A partir del ejercicio anterior, crea otro que pida al usuario que le indique la fecha, formada por día (1 al 31) y el mes (1=enero, 12=diciembre), y como respuesta muestre en pantalla el número de días que quedan hasta final de año.

class Ejercicio5
{
  static void Main()
  {
    int DIAS_ANUALES = 365;
    int diasActuales = DIAS_ANUALES - CalculadoraDeDias();

    Console.WriteLine($"Quedan {diasActuales} días hasta final de año.");

    Console.WriteLine("Fin del programa");

  }
  static int CalculadoraDeDias()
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

    return totalDias;
  }
}