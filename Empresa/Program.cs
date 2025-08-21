using System;
using Empresa;

class Program
{
    static void Main()
    {
        Vendedor vendedor1 = new Vendedor();
        vendedor1.nome = "Atos Silva";

        Gerente gerente1 = new Gerente();
        gerente1.nome = "Davi Lucas";

        Console.WriteLine($"Vendedor: {vendedor1.nome}, Comissão: {vendedor1.Comissao()}");
        Console.WriteLine($"Gerente: {gerente1.nome}, Comissão: {gerente1.Comissao()}");


    }
}
    
  
