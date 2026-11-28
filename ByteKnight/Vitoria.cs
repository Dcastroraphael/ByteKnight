namespace ByteKnight;

public sealed class Vitoria : TelaResultado
{
    public Vitoria(int pontos,int bits,int inimigos):base("VITÓRIA","O guardião caiu. O reino está livre da corrupção!",$"Pontos: {pontos}    |    BITS: {bits}    |    Derrotados: {inimigos}","NOVA PARTIDA",Color.Gold){}
}
