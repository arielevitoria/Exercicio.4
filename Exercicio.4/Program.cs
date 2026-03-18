using Exercicio._4;

class Program
{
    private static void Main(string[] args)
    {
        Biblioteca biblioteca = new Biblioteca();
        int opcao = 0;

        while (opcao != 7)
        {
            Console.WriteLine("===== BIBLIOTECA ESTADUAL =====");
            Console.WriteLine("1 - Cadastrar livro");
            Console.WriteLine("2 - Emprestar livro");
            Console.WriteLine("3 - Devolver livro");
            Console.WriteLine("4 - Listar Livros");
            Console.WriteLine("5 - Remover Livro");
            Console.WriteLine("6 - Sair");
            Console.Write("Escolha: ");

            opcao = int.Parse(Console.ReadLine());
            Console.WriteLine();
            switch (opcao)
            {
                case 1:
                    Console.WriteLine("Título do livro: ");
                    string titulo = Console.ReadLine();
                    Console.WriteLine("Autor: ");
                    string autor = Console.ReadLine();
                    Console.WriteLine("Código: ");
                    int codigo = int.Parse(Console.ReadLine());
                    Console.WriteLine("Quantidade de livros disponibilizados: ");
                    int emprestimo = int.Parse(Console.ReadLine());

                    biblioteca.CadastrarLivro(autor, codigo, titulo, emprestimo);
                    Console.WriteLine("Livro adicionado!");
                    break;
                case 2:
                    Console.WriteLine("Código do livro: ");
                    codigo = int.Parse(Console.ReadLine());

                    Livro livroEmprestado = biblioteca.BuscarLivro(codigo);

                    if (livroEmprestado != null)
                    {
                        Console.WriteLine("Quantidade para emprestar: ");
                        int quantidade = int.Parse(Console.ReadLine());

                        if (livroEmprestado.emprestar(quantidade))
                        {
                            Console.WriteLine("Empréstimo realizado!");
                        }
                        else
                        {
                            Console.WriteLine("Não foi possível realizar o empréstimo.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Livro não encontrado!");
                    }
                    break;

                case 3:
                    Console.WriteLine("Código do livro: ");
                    codigo = int.Parse(Console.ReadLine());

                    Livro devolve = biblioteca.BuscarLivro(codigo);

                    if (devolve != null)
                    {
                        Console.WriteLine("Quantidade para devolver: ");
                        int quantidade = int.Parse(Console.ReadLine());

                        if (devolve.devolver(quantidade))
                        {
                            Console.WriteLine("Devolução realizada!");
                        }
                        else
                        {
                            Console.WriteLine("Erro na devolução.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Livro não encontrado!");
                    }
                    break;
                case 4:
                    biblioteca.ListarLivros();
                    Console.WriteLine();
                    break;

                case 5:
                    Console.Write("Código do livro que deseja remover: ");
                    int codigoRemocao = int.Parse(Console.ReadLine());

                    biblioteca.RemoverLivro(codigoRemocao);
                    Console.WriteLine();
                    break;
            }
        }
    }
}