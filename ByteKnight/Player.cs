namespace ByteKnight;

public class Player : PictureBox
{
    public List<Bullet> balas { get; } = new();
    public int Direcao { get; private set; } = 1;
    public Rectangle Hitbox => Rectangle.FromLTRB(Left+20,Top+12,Right-17,Bottom-3);
    public Player()
    {
        Size = new Size(96,96);
        SizeMode = PictureBoxSizeMode.StretchImage;
        BackColor = Color.Transparent;
        Image = Assets.Get("cavaleiro.png");
        TabStop=false;
    }
    public void OlharPara(int direcao)
    {
        int nova=direcao<0?-1:1;
        if(nova==Direcao)return;
        Direcao=nova;
        Image=Direcao==1?Assets.Get("cavaleiro.png"):Assets.Variant("cavaleiro-esq","cavaleiro.png",Color.Empty,true);
    }
    public Bullet Atirar()
    {
        int x=Direcao>0?Right-12:Left-22;
        var bala=new Bullet(x,Bottom-48,Direcao);
        balas.Add(bala);
        return bala;
    }
}
