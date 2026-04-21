
// la solicitud del numero de la cual se realizara la tabala 
Console.WriteLine("ingrese el número para generar la tabla : ");
int num = int.Parse(Console.ReadLine());


Console.WriteLine($"\n-- Tabla de {num} ---"); // "$" determina que esta linia se colocara varialbles 

for (int i = 0; i <= 10; i++) // determinando el valor de la multiplicasion del 1 al 10
{
    int res = num * i;
    if (res < 20)
    {
        Console.WriteLine($"{num} x {i} = {res} [Rago Bajo]");
    }else
    {
        if (res <= 50) Console.WriteLine($"{num} x {i} = {res} [Rango Medio]");
        else Console.WriteLine($"{num} x {i} = {res} [Rango Alto]");
    }
}