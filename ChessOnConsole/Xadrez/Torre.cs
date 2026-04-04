using ChessOnConsole.Tabuleiro;

namespace ChessOnConsole.Xadrez
{
    public class Torre : Peca
    {
        public Torre(TabuleiroPartida tab, Cor cor) : base(tab, cor){
        }

        public override string ToString()
        {
            return "T";
        }
    }
}