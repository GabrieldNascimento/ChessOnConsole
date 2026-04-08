using ChessOnConsole.Tabuleiro;

namespace ChessOnConsole.Xadrez
{
    public class Torre : Peca
    {
        public Torre(TabuleiroPartida tab, Cor cor) : base(tab, cor){
        }

        private bool PodeMover(Posicao pos)
        {
            Peca p = Tabuleiro.RecuperarPeca(pos);
            return p is null || p.Cor != this.Cor;
        }
        public override bool[,] MovimentosPossiveis()
        {
            bool[,] mat = new bool[Tabuleiro.Linhas, Tabuleiro.Colunas];
            Posicao pos = new Posicao(0,0);

            //Verificação acima:
            pos.DefinirValores(Posicao.Linha - 1, Posicao.Coluna);
            while(Tabuleiro.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tabuleiro.RecuperarPeca(pos) != null && Tabuleiro.RecuperarPeca(pos).Cor != this.Cor)
                {
                    break;
                }
                pos.Linha--;    
            }

           
            //Verificação Leste:
            pos.DefinirValores(Posicao.Linha, Posicao.Coluna +1);
            while(Tabuleiro.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tabuleiro.RecuperarPeca(pos) != null && Tabuleiro.RecuperarPeca(pos).Cor != this.Cor)
                {
                    break;
                }
                pos.Coluna++;    
            }


            
            //Verificação Sul:
            pos.DefinirValores(Posicao.Linha + 1, Posicao.Coluna);
            while(Tabuleiro.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tabuleiro.RecuperarPeca(pos) != null && Tabuleiro.RecuperarPeca(pos).Cor != this.Cor)
                {
                    break;
                }
                pos.Linha++;    
            }

            //Verificação Oeste:
            pos.DefinirValores(Posicao.Linha, Posicao.Coluna - 1);
            while(Tabuleiro.PosicaoValida(pos) && PodeMover(pos))
            {
                mat[pos.Linha, pos.Coluna] = true;
                if (Tabuleiro.RecuperarPeca(pos) != null && Tabuleiro.RecuperarPeca(pos).Cor != this.Cor)
                {
                    break;
                }
                pos.Coluna--;    
            }


            return mat;
        }
        public override string ToString()
        {
            return "T";
        }
    }
}