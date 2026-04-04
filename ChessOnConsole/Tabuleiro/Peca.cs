namespace ChessOnConsole.Tabuleiro
{
    public class Peca
    {
        public Posicao Posicao { get; set; }
        public Cor Cor { get; protected set; }
        public TabuleiroPartida Tabuleiro { get; protected set; } 
        public int QuantidadeMovimentos { get; protected set; }   
        public Peca(TabuleiroPartida tabuleiro, Cor cor)
        {
            Tabuleiro = tabuleiro;
            Cor = cor;
            QuantidadeMovimentos = 0;
        }

        public void IncrementarMovimentos()
        {
            QuantidadeMovimentos++;
        }

    }
}