using ChessOnConsole.Tabuleiro;

namespace ChessOnConsole.Xadrez
{
    public class PartidaXadrez
    {
        public TabuleiroPartida tabuleiro {get; private set;}
        private int _turno;
        private Cor _jogadorAtual;

        public PartidaXadrez()
        {
            tabuleiro = new TabuleiroPartida(8,8);
            _turno = 1;
            _jogadorAtual = Cor.Branca;

        }

        public void ExecutarMovimento(Posicao origem, Posicao destino)
        {
            Peca peca = tabuleiro.RetirarPeca(origem);
            peca.IncrementarMovimentos();
            Peca pecaCapturada = tabuleiro.RetirarPeca(destino);
            tabuleiro.ColocarPeca(peca,destino);
        }

        //-----------------
        // Método auxiliar
        //-----------------
        private void PopularPecas()
        {
            tabuleiro.ColocarPeca(new Rei(tabuleiro, Cor.Branca), new PosicaoXadrez('c',1).ConverterPosicao());

        }

    }
}
