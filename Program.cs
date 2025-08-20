using System;
using System.Linq;
using Contratacao;
class Program
{
    static void Main(string[] args)
    {
        using (var contexto = new CinemaDbContext())
        {
            var atores = contexto.Atores.ToList();
            foreach (var ator in atores)
            {
                Console.WriteLine($"{ator.PrimeiroNome} {ator.UltimoNome}");
            }

        }
    }
}