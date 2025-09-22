using System;
using Intro;

int[] arreglo_numeros = new int[10];
string[] arreglo_texto = {"d", "s", "dsds"};
bool[] arreglo_bool = new bool[5];

List<int> lista_int = new List<int>();
/*lista_int.Add(2);
lista_int.Add(23);
lista_int.Add(6);

for (int i = 0; i < lista_int.Count; i++)
{
    Console.WriteLine(lista_int[i]);
}
*/
Console.Write("cuantos numero quiere: ");
int n = Convert.ToInt32(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    Console.Write("ingrese un numero: ");
    int num = Convert.ToInt32(Console.ReadLine());
    lista_int.Add(num);
}
Console.WriteLine(" ");
for (int i = 0; i < lista_int.Count; i++)
{
    int numero = lista_int[i];

    if (Numeros.espar(numero))
    {
        Console.WriteLine($"el numero {i + 1} es par");
    }
    else
    {
        Console.WriteLine($"el numero {i + 1} es impar");
    }

    Console.WriteLine($"el factorial {i + 1} es: {Numeros.factorial(numero)}");

    if (Numeros.esprimo(numero))
    {
        Console.WriteLine($"el numero {i + 1} es primo.");
    }
    else
    {
        Console.WriteLine($"el numero {i + 1} no es primo.");
    }

    Console.WriteLine(" ");
}


