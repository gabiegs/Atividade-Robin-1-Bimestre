using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Aluno
    {
        public int RA;
        public string Nome;
        public double NotaProva;
        public double NotaTrabalho;
        public double NotaFinal;

        public void ReceberDados(int ra, string nome, double notaProva, double notaTrabalho)
        {
            Console.WriteLine("Digite o RA do aluno:");
            RA = int.Parse(Console.ReadLine());
            Console.WriteLine("Nome do aluno:");
            Nome = Console.ReadLine();
            Console.WriteLine("Nota da prova:");
            NotaProva = double.Parse(Console.ReadLine());
            Console.WriteLine("Nota do trabalho:");
            NotaTrabalho = double.Parse(Console.ReadLine());
        }

        public void CalcularMedia(double media)
        {
            media = (NotaProva + NotaTrabalho) / 2;
            NotaFinal = media;
        }

        public void CalcularNotaFinal(double media)
        {
            if (NotaFinal >= 6)
            {
                Console.WriteLine("Aprovado!");
            }
            else
            {
                Console.WriteLine($"Reprovado, você precisa de {10 - (NotaFinal / 2)} pontos para passar.");
            }
        }

        public void ImprimirNotaFinal()
        {
            Console.WriteLine("Nota final: " + NotaFinal);
        }
    }
}
