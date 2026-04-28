using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade7
{
    internal class Filme
    {

        public string Titulo;
        public string Genero;
        public int DuracaoEmMin;
        public int ClassificacaoIndicativa;
        public Filme(string titulo, string genero, int duracaoEmMin, int classificacaoIndicativa)
        {
            Console.WriteLine("Nome do filme:");
            titulo = Console.ReadLine();
            while (titulo == "")
            {
                Console.WriteLine("O título do filme não pode ser vazio. Por favor, insira um título válido:");
                titulo = Console.ReadLine();
            }
            Titulo = titulo;

            Console.WriteLine("Gênero do filme:");
            genero = Console.ReadLine();
            if (genero == "")
            {
                genero = "Gênero não informado";
            }
            Genero = genero;

            Console.WriteLine("Duração do filme em minutos:");
            duracaoEmMin = int.Parse(Console.ReadLine());
            if (duracaoEmMin <= 0)
            {
                duracaoEmMin = 1;
            }
            DuracaoEmMin = duracaoEmMin;

            Console.WriteLine("Classificação indicativa do filme:");
            classificacaoIndicativa = int.Parse(Console.ReadLine());
            if (classificacaoIndicativa < 0)
            {
                classificacaoIndicativa = 0;
            }
            ClassificacaoIndicativa = classificacaoIndicativa;
        }
        public void ExibirResumo()
        {
            Console.WriteLine($"Título: {Titulo}");
            Console.WriteLine($"Gênero: {Genero}");
            Console.WriteLine($"Duração: {DuracaoEmMin} minutos");
            Console.WriteLine($"Classificação indicativa: {ClassificacaoIndicativa} anos");

        }
        public void EPermitido(int idade)
        {
            Console.Write("Informe sua idade: ");
            idade = int.Parse(Console.ReadLine());
            if (idade >= ClassificacaoIndicativa)
            {
                Console.WriteLine("Você pode assistir a este filme.");
            }
            else
            {
                Console.WriteLine("Você não pode assistir a este filme.");
            }

        }
        public void AlterarDuracao(int novaDuracao)
        {
            Console.Write("Informe a nova duração do filme em minutos: ");
            novaDuracao = int.Parse(Console.ReadLine());
            if (novaDuracao > 0)
            {
                DuracaoEmMin = novaDuracao;
                Console.WriteLine($"A duração do filme foi alterada para {DuracaoEmMin} minutos.");
            }
            else
            {
                Console.WriteLine("A duração deve ser um número positivo. A duração do filme não foi alterada.");
            }
        }
    }
}