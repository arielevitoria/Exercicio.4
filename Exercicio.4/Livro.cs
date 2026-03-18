using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Exercicio._4
{
    class Livro
    {
        public string Autor;
        private int Codigo;
        public string Titulo;
        private int Quantidade;

        public int CodigoLivraria
        {
            get { return Codigo; }
            set { Codigo = value; }
        }

        public int QuantidadeDisponiveis
        {
            get { return Quantidade; }
            set { Quantidade = value; }
        }

        public void mostrarLivros()
        {
            Console.WriteLine("");
            Console.WriteLine("----------------");
            Console.WriteLine("Dados dos livros:");
            Console.WriteLine("Título do livro: " + Titulo);
            Console.WriteLine("Autor: " + Autor);
            Console.WriteLine("Código do livro: " + Codigo);
            Console.WriteLine("Quantidade de livros disponíveis: " + Quantidade);
        }

        public bool emprestar(int quanti)
        {
            if (quanti <= 0)
            {
                Console.WriteLine("Qantidade de livros inválida!");
                return false;
            }
            if (Quantidade < quanti)
            {
                Console.WriteLine("Livros insuficientes!");
                return false;
            }
            else
            {
                Quantidade = Quantidade - quanti;
                Console.WriteLine("Livro " + Titulo + " foi emprestado!");
                return true;
            }
        }

        public bool devolver(int quanti)
        {
            if (quanti <= 0)
            {
                Console.WriteLine("Quantidade indisponivel!");
                return false;
            }

            Quantidade = Quantidade + quanti;

            Console.WriteLine("O livro " + Titulo + " foi devolvido corretamente!");
            return true;
        }
    }
}