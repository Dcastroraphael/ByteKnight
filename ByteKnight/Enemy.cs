using System.ComponentModel;
namespace ByteKnight;

public class Enemy : PictureBox
{
    public int Id { get; }
    public int Vida { get; private set; }
    public int VidaMax { get; }
    public int Pontos { get; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Direcao { get; protected set; }=-1;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Velocidade { get; protected set; }
    public int MinX { get; }
    public int MaxX { get; }
    public virtual bool Atirador=>false;
    public virtual int IntervaloTiro=>100;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int EsperaTiro { get; set; }=70;
    public Rectangle Hitbox=>Rectangle.Inflate(Bounds,-3,-3);
    public Enemy(int id,SpawnEnemy spawn,int vida=1,int velocidade=3,int pontos=100,int largura=72,int altura=60,Color? cor=null)
    {
        Id=id; Vida=VidaMax=vida; Velocidade=velocidade; Pontos=pontos;
        MinX=spawn.Min;MaxX=spawn.Max;
        Size=new Size(largura,altura); Location=new Point(spawn.X,spawn.Chao-altura);
        BackColor=Color.Transparent; SizeMode=PictureBoxSizeMode.StretchImage;TabStop=false;
        Image=Assets.Get($"sprites/{spawn.Tipo.ToString().ToLowerInvariant().Replace("chefe","boss")}.png");
    }
    public bool ReceberDano(int dano){Vida=Math.Max(0,Vida-dano);return Vida==0;}
    public virtual void Mover(Player jogador)
    {
        Left+=Direcao*Velocidade;
        if(Left<=MinX){Left=MinX;Direcao=1;}
        if(Left>=MaxX){Left=MaxX;Direcao=-1;}
    }
}
public class EnemyTank : Enemy
{
    public EnemyTank(int id,SpawnEnemy spawn):base(id,spawn,3,2,300,90,76,Color.SlateGray){}
}
public class EnemyAtirador : Enemy
{
    public EnemyAtirador(int id,SpawnEnemy spawn):base(id,spawn,2,1,400,76,64,Color.MediumPurple){}
    public override bool Atirador=>true;
    public override int IntervaloTiro=>105;
}
public class Boss : Enemy
{
    public Boss(int id,SpawnEnemy spawn):base(id,spawn,15,3,2000,150,128,Color.Crimson){EsperaTiro=IntervaloTiro;}
    public override bool Atirador=>true;
    public override int IntervaloTiro=>Vida<=7?76:105;
    public override void Mover(Player jogador){Velocidade=Vida<=7?6:3;base.Mover(jogador);}
}
