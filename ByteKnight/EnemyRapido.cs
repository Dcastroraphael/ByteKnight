namespace ByteKnight;

public class EnemyRapido : Enemy
{
    public EnemyRapido(int id,SpawnEnemy spawn):base(id,spawn,1,6,200,66,56,Color.OrangeRed){}
    public override void Mover(Player jogador)
    {
        if(Math.Abs(jogador.Left-Left)<340) Direcao=jogador.Left<Left?-1:1;
        base.Mover(jogador);
    }
}
