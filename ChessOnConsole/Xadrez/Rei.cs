using ChessOnConsole.Tabuleiro;

namespace ChessOnConsole.Xadrez
{
    public class Rei : Peca
    {
        public Rei(TabuleiroPartida tab, Cor cor) : base(tab, cor){
        }

        public override string ToString()
        {
            return "R";
        }

        

    }
}