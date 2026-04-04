using ChessOnConsole.Tabuleiro;
namespace ChessOnConsole.Xadrez
{
    public class PosicaoXadrez
    {
        public char Coluna;
        public int Linha;

        public PosicaoXadrez(char coluna, int linha)
        {
            Coluna = coluna;
            Linha = linha;            
        }


        public Posicao ConverterPosicao()
        {
            return new Posicao( 8 - Linha, Coluna - 'a');
        }
        public override string ToString()
        {
            return "" + Coluna + Linha;
        }

    }
}