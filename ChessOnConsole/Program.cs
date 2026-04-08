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
                
                while(!partidaXadrez._terminada)
                {
                    try
                    {
                        Console.Clear();
                        Tela.ImprimirTabuleiro(partidaXadrez.tabuleiro);

                        System.Console.WriteLine();
                        System.Console.WriteLine("Turno : " + partidaXadrez._turno);
                        System.Console.WriteLine("Aguardando jogada: " + partidaXadrez._jogadorAtual);

                        Console.Write("Posicão de origem: ");
                        Posicao origem = Tela.LerPosicao().ConverterPosicao();
                        
                        partidaXadrez.ValidarPosicaoDeOrigem(origem);

                        bool[,] posicoesPossiveis = partidaXadrez.tabuleiro.RecuperarPeca(origem).MovimentosPossiveis();

                        Console.Clear();
                        Tela.ImprimirTabuleiro(partidaXadrez.tabuleiro, posicoesPossiveis);

                        Console.WriteLine();

                        Console.Write("Posicão de Destino: ");
                        Posicao destino = Tela.LerPosicao().ConverterPosicao();
                        partidaXadrez.ValidarPosicaoDeDestino(origem, destino);

                        partidaXadrez.RealizaJogada(origem, destino);
                    }
                    catch(TabuleiroException ex)
                    {
                        System.Console.WriteLine("Erro: " + ex.Message);
                        Console.ReadLine();
                    }
                    
                }
                
            }
            catch (TabuleiroException ex)
            {
                Console.Write(ex.Message);
            }
        }
    }
}