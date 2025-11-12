//Alison Civiero-451219
using System;

class Program
{

    static void Main()
    {
        string[] nomes = { "alison", "ana", "jean", "julio", "leticia", "jonathan", "lucas", "julia", "fernanda", "rafael" };
    
        Console.WriteLine("digite o nome que deseja buscar: ");
        string nomeBuscado = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < nomes.Length; i++)
        {
            if (nomes[i].Equals(nomeBuscado, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Encontra-se na posição: " + i);
                encontrado = true;
                break;
            }
        } 
   
         if (!encontrado)
        {
         Console.WriteLine("Nome não encontrado.");
        }
    }
}







