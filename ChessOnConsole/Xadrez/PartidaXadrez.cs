using ChessOnConsole.Tabuleiro;

namespace ChessOnConsole.Xadrez
{
    public class PartidaXadrez
    {
        public TabuleiroPartida tabuleiro {get; private set;}
        public int _turno {get; private set;}
        public Cor _jogadorAtual {get; private set;}
        private HashSet<Peca> _pecas;
        private HashSet<Peca> _capturadas;

        public bool _terminada {get; private set;}
        public PartidaXadrez()
        {
            tabuleiro = new TabuleiroPartida(8,8);
            _turno = 1;
            _jogadorAtual = Cor.Branca;
            _terminada = false;
            _pecas = new HashSet<Peca>();
            _capturadas = new HashSet<Peca>();
            PopularPecas();

        }
        public void ValidarPosicaoDeDestino(Posicao origem, Posicao destino)
        {
            if (!tabuleiro.RecuperarPeca(origem).PodeMoverPara(destino))
            {
               throw new TabuleiroException("Você não pode mover para esse destino!"); 
            }
        }
        public void ValidarPosicaoDeOrigem(Posicao pos)
        {
            Peca peca = tabuleiro.RecuperarPeca(pos);

            if (peca is null)
                throw new TabuleiroException("Não existe peça nesas posição!");
            
            if(peca.Cor != _jogadorAtual)
                throw new TabuleiroException("A peça escolhida não é sua!");
                
            if(!peca.ExisteMovimentoPossivel()) 
                throw new TabuleiroException("A peça escolhida não pode mover!");
        }
        public void ExecutarMovimento(Posicao origem, Posicao destino)
        {
            Peca peca = tabuleiro.RetirarPeca(origem);
            peca.IncrementarMovimentos();
            if(tabuleiro.RecuperarPeca(destino) != null)
            {
                Peca pecaCapturada = tabuleiro.RetirarPeca(destino);
                _capturadas.Add(pecaCapturada);
            }
            tabuleiro.ColocarPeca(peca,destino);
        }

        public void RealizaJogada(Posicao origem, Posicao destino)
        {
            ExecutarMovimento(origem, destino);
            _turno++;
            MudaJogador();
        }

        public void MudaJogador()
        {
            if(_jogadorAtual == Cor.Branca) _jogadorAtual = Cor.Preta;
            else _jogadorAtual = Cor.Branca;
        }

        public HashSet<Peca> PecasCapturadas(Cor cor)
        {
            HashSet<Peca> pecasCapturadas = new HashSet<Peca>();
            foreach (Peca peca in _capturadas)
            {
                if(peca.Cor == cor)
                {
                    pecasCapturadas.Add(peca);
                }
            }

            return pecasCapturadas;
        }

        public HashSet<Peca> PecasEmJogo(Cor cor)
        {
            HashSet<Peca> aux = new HashSet<Peca>();
            foreach (Peca peca in _pecas)
            {
                if(peca.Cor == cor)
                {
                    aux.Add(peca);
                }
            }
            
            aux.ExceptWith(_capturadas);
            return aux;
        }

        //-----------------
        // Método auxiliar
        //-----------------
        public void ColocarNovaPeca(char coluna, int linha, Peca peca)
        {
            tabuleiro.ColocarPeca(peca,new PosicaoXadrez(coluna, linha).ConverterPosicao());
            _pecas.Add(peca);
        }
        private void PopularPecas()
        {
            ColocarNovaPeca('c', 1, new Rei(tabuleiro, Cor.Branca));
            ColocarNovaPeca('c', 3, new Rei(tabuleiro, Cor.Preta));
            ColocarNovaPeca('b', 1, new Rei(tabuleiro, Cor.Branca));
            ColocarNovaPeca('b', 3, new Rei(tabuleiro, Cor.Preta));

        }

    }
}
