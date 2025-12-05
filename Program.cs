using System;
using EAD_atividade;

class Program
{
    static void Main()
    {
        Produto produto = new Produto(); 
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== Sistema de Gerenciamento de Produtos ===");
            Console.WriteLine("1 - Cadastrar produto");
            Console.WriteLine("2 - Exibir produto");
            Console.WriteLine("3 - Exibir valor total em estoque");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    produto = CadastrarProduto(); 
                    break;
                case 2:
                    ExibirProduto(produto); 
                    break;
                case 3:
                    ExibirValorTotal(produto); 
                    break;
                case 4:
                    Console.WriteLine("Saindo do sistema...");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }

            if (opcao != 4)
            {
                Console.WriteLine("Pressione qualquer tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcao != 4);
    }

    
    static Produto CadastrarProduto()
    {
        Console.Write("Digite o nome do produto: ");
        string nome = Console.ReadLine();
        Console.Write("Digite o preço do produto: ");
        double preco = double.Parse(Console.ReadLine());
        Console.Write("Digite a quantidade do produto: ");
        int quantidade = int.Parse(Console.ReadLine());

        return new Produto { Nome = nome, Preco = preco, Quantidade = quantidade };
    }

    
    static void ExibirProduto(Produto produto)
    {
        Console.WriteLine($"Nome: {produto.Nome}");
        Console.WriteLine($"Preço: {produto.Preco:C}");
        Console.WriteLine($"Quantidade: {produto.Quantidade}");
    }

    
    static void ExibirValorTotal(Produto produto)
    {
        Console.WriteLine($"Valor total em estoque: {produto.ValorTotal():C}");
    }
}
