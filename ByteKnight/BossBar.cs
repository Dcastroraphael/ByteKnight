namespace ByteKnight;

internal sealed class BossBar : Control
{
    private int atual,maximo;
    private readonly Font letra=new("Segoe UI",10,FontStyle.Bold);
    public BossBar(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Opaque,true);TabStop=false;}
    public void Definir(int hp,int max){if(atual==hp&&maximo==max&&Visible==(max>0))return;atual=hp;maximo=max;Visible=max>0;Invalidate();}
    protected override void OnPaint(PaintEventArgs e)
    {var g=e.Graphics;g.Clear(Color.FromArgb(20,24,34));g.FillRectangle(Brushes.Maroon,2,2,Width-4,Height-4);if(maximo>0)g.FillRectangle(Brushes.IndianRed,2,2,(Width-4)*atual/maximo,Height-4);g.DrawRectangle(Pens.Wheat,1,1,Width-3,Height-3);TextRenderer.DrawText(g,$"GUARDIÃO DO NÚCLEO  {atual}/{maximo}",letra,ClientRectangle,Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter);}
    protected override void Dispose(bool disposing){if(disposing)letra.Dispose();base.Dispose(disposing);}
}
