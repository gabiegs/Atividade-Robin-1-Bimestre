using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade3
{
    internal class Produto
    {
        public int CodigoProduto;
        public string NomeProduto;
        public double Preco;
        public int QuantidadeEstoque;

        public void ReceberDados()
        {
            Console.WriteLine("Digite o código do produto:");
            CodigoProduto = int.Parse(Console.ReadLine());
            Console.WriteLine("Digite o nome do produto:");
            NomeProduto = Console.ReadLine();
            Console.WriteLine("Digite o preço do produto:");
            Preco = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite a quantidade em estoque:");
            QuantidadeEstoque = int.Parse(Console.ReadLine());
        }

        public void AdicionarEstoque(int quantidade)
        {
            Console.WriteLine("Digite a quantidade a ser adicionada ao estoque:");
            quantidade = int.Parse(Console.ReadLine());
            QuantidadeEstoque += quantidade;
        }

        public void RemoverEstoque(int quantidade)
        {
            Console.WriteLine("Digite a quantidade a ser removida do estoque:");
            quantidade = int.Parse(Console.ReadLine());
            if (quantidade > QuantidadeEstoque)
            {
                Console.WriteLine("Quantidade insuficiente em estoque.");
                return;
            }
            else
            {
                QuantidadeEstoque -= quantidade;
            }
        }

        public void MostrarProduto()
        {
            Console.WriteLine($"Código do Produto: {CodigoProduto}");
            Console.WriteLine($"Nome do Produto: {NomeProduto}");
            Console.WriteLine($"Preço: {Preco}");
            Console.WriteLine($"Quantidade em Estoque: {QuantidadeEstoque}");
        }
    }
}