namespace ChessOnConsole.Tabuleiro
{
    public class TabuleiroPartida
    {
        public int Linhas { get; set; }
        public int Colunas { get; set; }
        private Peca[,] _pecas;

        public TabuleiroPartida(int linhas, int colunas)
        {
            Linhas = linhas;
            Colunas = colunas;
            _pecas = new Peca[linhas, colunas];
        }

        public Peca RecuperarPeca(int linha, int coluna)
        {
            return _pecas[linha, coluna];
        }

        public Peca RecuperarPeca(Posicao posicao)
        {
            return _pecas[posicao.Linha, posicao.Coluna];
        }    

        public void ColocarPeca(Peca p, Posicao pos)
        {
            if (ExistePeca(pos))
            {
                throw new TabuleiroException("Já existe uma peça nessa posição");
            }
            _pecas[pos.Linha, pos.Coluna] = p;
            p.Posicao = pos;
        }

        public Peca RetirarPeca(Posicao pos)
        {
            if (!ExistePeca(pos))
            {
                throw new TabuleiroException("Não existe uma peça nessa posição");
            }
            Peca aux = _pecas[pos.Linha, pos.Coluna];
            aux
            .Posicao = null;
            _pecas[pos.Linha, pos.Coluna] = null;
            return aux;
        }

        public bool ExistePeca(Posicao pos)
        {
            ValidarPosicao(pos);
            return RecuperarPeca(pos) != null;
        }

        //Em relação as dimensões do tabuleiro, só faz o teste
        public bool PosicaoValida(Posicao pos)
        {
            if(pos.Linha < 0 || pos.Linha >= Linhas || pos.Coluna < 0 || pos.Coluna >= Colunas)
            {
                return false;
            }
            return true;
        }

        //Lança exceção (força regra)
        public void ValidarPosicao(Posicao pos)
        {
            if (!PosicaoValida(pos))
            {
                throw new TabuleiroException("Posição inválida");
            }
        }


    }
}