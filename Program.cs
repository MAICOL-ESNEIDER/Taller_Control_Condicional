using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese un número entero: ");
        
        int numero;
        bool esNumeroValido = int.TryParse(Console.ReadLine(), out numero);

        if (esNumeroValido)
        {
            string resultado = CheckNumber(numero);
            Console.WriteLine(resultado);
        }
        else
        {
            Console.WriteLine("Entrada no válida. Debe ingresar un número entero.");
        }
    }

    static string CheckNumber(int number)
    {
        if (number > 0)
        {
            return "El número es positivo";
        }
        else if (number < 0)
        {
            return "El número es negativo";
        }
        else
        {
            return "El número es cero";
        }
    }
}