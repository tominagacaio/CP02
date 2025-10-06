using checkpoint02;
using System.Collections.Generic;
using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Criando uma instância da classe Livro
            Livro meuLivro = new Livro("quarta asa", "George Orwell", 1949);

            // Chamando o método ExibirInformacoes
            meuLivro.ExibirInformacoes();

            // Aguarda o usuário pressionar uma tecla (opcional, útil se estiver rodando via Console)
            Console.ReadLine();



            // Exercicio 6
            List<Veiculo> veiculos = new List<Veiculo>
            {
                new Carro(),
                new Caminhao(),
                new Moto()
            };

            foreach (Veiculo v in veiculos)
            {
                v.Acelerar();
            }

            Console.ReadLine();
        }
    }
}