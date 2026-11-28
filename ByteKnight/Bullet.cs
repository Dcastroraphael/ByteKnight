namespace ByteKnight;

public class Bullet : PictureBox
{
    public int Direcao { get; }
    public int Velocidade { get; }
    public bool Hostil { get; }
    public Rectangle Trajeto { get; private set; }
    public Bullet(int x,int y,int direcao=1,bool hostil=false,int velocidade=10)
    {
        Direcao=direcao<0?-1:1; Hostil=hostil; Velocidade=velocidade;
        Location=new Point(x,y); Size=new Size(34,22);
        SizeMode=PictureBoxSizeMode.StretchImage; BackColor=Color.Transparent; TabStop=false;
        Image=hostil?Assets.Variant(Direcao<0?"bala-hostil-esq":"bala-hostil-dir","bala.png",Color.Red,Direcao<0):
            Direcao<0?Assets.Variant("bala-esq","bala.png",Color.Empty,true):Assets.Get("bala.png");
        Trajeto=Bounds;
    }
    public void Mover(){Rectangle anterior=Bounds;Left+=Velocidade*Direcao;Trajeto=Rectangle.Union(anterior,Bounds);}
    public bool SaiuDaTela(int larguraMundo)=>Right<0||Left>larguraMundo;
    public bool SaiuDaTela()=>Parent!=null&&SaiuDaTela(Parent.ClientSize.Width);
}
