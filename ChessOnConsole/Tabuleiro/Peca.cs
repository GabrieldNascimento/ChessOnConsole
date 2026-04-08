namespace ChessOnConsole.Tabuleiro
{
    public abstract class Peca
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

        public bool PodeMoverPara(Posicao pos)
        {
            return MovimentosPossiveis()[pos.Linha, pos.Coluna];
        }

        public bool ExisteMovimentoPossivel()
        {
            bool[,] mat = MovimentosPossiveis();
            for(int i = 0; i <Tabuleiro.Linhas; i++)
            {
                for (int j = 0; j< Tabuleiro.Colunas; j++)
                {
                    if (mat[i, j])
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public abstract bool[,] MovimentosPossiveis();
        public void IncrementarMovimentos()
        {
            QuantidadeMovimentos++;
        }

    }
}