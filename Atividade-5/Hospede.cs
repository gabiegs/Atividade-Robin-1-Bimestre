using System;
using System.Collections.Generic;
using System.Text;

namespace Atividade5
{
    internal class Hospede
    {
        public string Nome;
        public string cpf;
        public string telefone;

        public void ReceberDados()
        {
            Console.WriteLine("Digite o nome do hóspede:");
            Nome = Console.ReadLine();
            Console.WriteLine("Digite o CPF do hóspede:");
            cpf = Console.ReadLine();
            Console.WriteLine("Digite o telefone do hóspede:");
            telefone = Console.ReadLine();
        }

        public void MostrarDados()
        {
            Console.WriteLine("Nome do hóspede: " + Nome);
            Console.WriteLine("CPF do hóspede: " + cpf);
            Console.WriteLine("Telefone do hóspede: " + telefone);
        }

        public void AtualizarTelefone(string novoTelefone)
        {
            novoTelefone = Console.ReadLine();
            telefone = novoTelefone;
        }
    }
}
