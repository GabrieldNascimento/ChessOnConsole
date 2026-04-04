using System;
using ChessOnConsole.Tabuleiro;
using ChessOnConsole.Xadrez;
namespace ChessOnConsole
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {
              PartidaXadrez partidaXadrez = new PartidaXadrez();  
              Tela.ImprimirTabuleiro(partidaXadrez.tabuleiro);
            }
            catch (TabuleiroException ex)
            {
                Console.Write(ex.Message);
            }
        }
    }
}