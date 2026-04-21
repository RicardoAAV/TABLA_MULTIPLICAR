
// la solicitud del numero de la cual se realizara la tabala 
Console.WriteLine("ingrese el número para generar la tabla : ");
int numero = int.Parse(Console.ReadLine());


Console.WriteLine($"\n-- Tabla de {numero} ---"); // "$" determina que esta linia se colocara varialbles 

for (int i = 0; i <= 10; i++) // determinando el valor de la multiplicasion del 1 al 10
{
    int resultado = numero * i;
    if (resultado < 20)
    {
        Console.WriteLine($"{numero} x {i} = {resultado} (Resultado Bajo)");
    }else
    {
        if (resultado <= 50) Console.WriteLine($"{numero} x {i} = {resultado} (Resultado Medio)");
        else Console.WriteLine($"{numero} x {i} = {resultado} (Resultado Alto)");
    }
}