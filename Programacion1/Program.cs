Console.WriteLine("Ingrese su sueldo actual:");
double sueldo = double.Parse(Console.ReadLine());

double aumento = sueldo * 0.15;
double sueldoFinal = sueldo + aumento;

Console.WriteLine($"Su aumento es de: ${aumento}");
Console.WriteLine($"El sueldo final con el 15% es: ${sueldoFinal}");