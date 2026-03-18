using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Exercicio._4
{
    class Biblioteca
    {
        public List<Livro> Livros = new List<Livro>();
        public void CadastrarLivro(String autor, int codigo, String titulo, int quantidade)
        {

            Livro novoLivro = new Livro();
            novoLivro.Autor = autor;
            novoLivro.Titulo = titulo;
            novoLivro.CodigoLivraria = codigo;
            novoLivro.QuantidadeDisponiveis = quantidade;

            Livros.Add(novoLivro);
        }
        public void ListarLivros()
        {
            if (Livros.Count == 0)
            {
                Console.WriteLine("Nenhuma livro encontrado.");
                Console.WriteLine("-------------------------");
            }
            else
            {
                foreach (Livro livro in Livros)
                {
                    livro.mostrarLivros();
                }
            }
        }
        public Livro BuscarLivro(int codigo)
        {
            return Livros.Find(l => l.CodigoLivraria == codigo);
        }
        public void RemoverLivro(int codigo)
        {
            Livro livro = BuscarLivro(codigo);

            if (livro != null)
            {
                Livros.Remove(livro);
                Console.WriteLine("Livro removido!");
            }
            else
            {
                Console.WriteLine("Livro não encontrado.");
            }
        }

    }
}

