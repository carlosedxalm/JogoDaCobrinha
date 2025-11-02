using JogoDaCobrinha;

const int larguraTela = 69;
const int alturaTela = 29;
const string caractereCobra = "□";

string[,] tela = new string[larguraTela, alturaTela];
bool jogoRodando = true;

List<Coordenada> coordenadasCobra = new List<Coordenada>();
Direcao direcaoAtual = Direcao.Direita;
int placar = 0;
Ramdom ramdom = new();

IniciarJogo();

void IniciarJogo()
{
    CriarCobra();
    CriarComida();
    LerTeclas();

    while (jogoRodando)
    {
        TransLadarCobra();
        Renderizar();
                System.Threading.Thread.Sleep(50);
    }

    FimDeJogo();


}

void FimDeJogo()
{
    throw new NotImplementedException();
}

void Renderizar()
{
    throw new NotImplementedException();
}

void TransLadarCobra()
{
    throw new NotImplementedException();
}

void CriarCobra()
{
    coordenadasCobra.Add(new Coordenada(larguraTela / 7, alturaTela / 14));
    coordenadasCobra.Add(new Coordenada(larguraTela / 8, alturaTela / 14));
    coordenadasCobra.Add(new Coordenada(larguraTela / 9, alturaTela / 14));
    AtualizarPosicaoCobra();
}

void AtualizarPosicaoCobra()
{
    for(int l = 0; larguraTela; l++)
    {
               for(int a = 0; a < alturaTela; a++)
        {
            var posicvaoDeveConterCobra = coordenadasCobra.Any(coordenada => coordenada.X == l && coordenada.Y == a);
            if (posicvaoDeveConterCobra)
            {
                tela[l, a] = caractereCobra;
                continue;
            }

            if (tela[l, a] == caractereCobra)
            {
                tela[l, a] = " ";
            }
        }

    }
}

void CriarComida()
{
    throw new NotImplementedException();
}

void LerTeclas()
{
    throw new NotImplementedException();
}