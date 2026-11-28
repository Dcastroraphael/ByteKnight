namespace ByteKnight;

public sealed class GameOver : TelaResultado
{
    public GameOver(int pontos,int bits,int inimigos,int fase):base("GAME OVER",$"Sua jornada terminou na fase {fase}.",$"Pontos: {pontos}    |    BITS: {bits}    |    Derrotados: {inimigos}","TENTAR NOVAMENTE",Color.Tomato){}
}
