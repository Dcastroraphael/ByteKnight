using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace ByteKnight;

// Apenas uma superfície visível. As entidades mantêm coordenadas de mundo.
internal sealed class WorldPanel : Panel
{
    private const int LarguraVisivel=960, AlturaVisivel=480;
    private LevelData? fase;
    private Bitmap? cenario;
    private Action<Graphics, Rectangle>? desenharEntidades;
    private int cameraX;
    private bool checkpointAtivo, portalAberto;
    private int quadros;

    public WorldPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
        ResizeRedraw=true;
    }

    public void ConfigurarDesenho(Action<Graphics, Rectangle> desenho) => desenharEntidades=desenho;
    public void DefinirFase(LevelData nova)
    {
        if(ReferenceEquals(fase,nova) && cenario!=null)return;
        fase=nova;
        cenario?.Dispose();
        cenario=null;
        cenario=new Bitmap(nova.Largura,AlturaVisivel,PixelFormat.Format32bppPArgb);
        using var g=Graphics.FromImage(cenario);
        g.Clear(Color.Black);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        int reino=Array.IndexOf(LevelManager.Fases,nova);
        var fundo=Assets.Get($"backgrounds/reino{reino+1}.png");
        for(int x=0;x<nova.Largura;x+=960)
            g.DrawImage(fundo,new Rectangle(x,0,LarguraVisivel,AlturaVisivel),new Rectangle(0,0,fundo.Width,fundo.Height),GraphicsUnit.Pixel);
        
        using var terra=new SolidBrush(Color.FromArgb(43,40,54));
        using var topo=new SolidBrush(ControlPaint.Light(nova.Cor));
        using var linha=new Pen(Color.FromArgb(70,255,255,255));
        foreach(var p in nova.Plataformas)
        {
            g.FillRectangle(terra,p);g.FillRectangle(topo,p.X,p.Y,p.Width,6);
            for(int x=p.X+20;x<p.Right;x+=32)g.DrawLine(linha,x,p.Y+8,x,Math.Min(p.Bottom,p.Y+25));
        }
        foreach(var a in LevelManager.Armadilhas[reino])
        {
            for(int x=a.Left;x<a.Right;x+=8)g.FillPolygon(Brushes.IndianRed,new[]{new Point(x,a.Bottom),new Point(Math.Min(a.Right,x+4),a.Top),new Point(Math.Min(a.Right,x+8),a.Bottom)});
        }
    }
    public void DefinirCamera(int x)=>cameraX=x;
    public void DefinirMarcadores(bool checkpoint,bool portal){checkpointAtivo=checkpoint;portalAberto=portal;}
    public int ConsumirQuadros(){int n=quadros;quadros=0;return n;}
    protected override void OnPaintBackground(PaintEventArgs e) { }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g=e.Graphics;
        if(fase==null || cenario==null){g.Clear(Color.Black);return;}
        var visivel=new Rectangle(cameraX,0,LarguraVisivel,AlturaVisivel);
        // Copia somente a região visível do cenário pré-renderizado, sem escala.
        g.InterpolationMode=InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode=PixelOffsetMode.Half;
        g.DrawImage(cenario,ClientRectangle,visivel,GraphicsUnit.Pixel);
        var estado=g.Save();
        g.ScaleTransform(Width/(float)LarguraVisivel,Height/(float)AlturaVisivel);
        g.TranslateTransform(-cameraX,0);
        int cx=fase.Checkpoint;
        if(visivel.IntersectsWith(new Rectangle(cx-2,350,40,82)))
        {
            using var haste=new Pen(Color.Gainsboro,3);
            using var flag=new SolidBrush(checkpointAtivo?Color.LimeGreen:Color.Goldenrod);
            g.DrawLine(haste,cx,430,cx,356);
            g.FillPolygon(flag,new[]{new Point(cx,356),new Point(cx+35,369),new Point(cx,382)});
            g.FillRectangle(Brushes.DarkSlateGray,cx-29,326,94,23);
            using var fonte=new Font("Segoe UI",9,FontStyle.Bold,GraphicsUnit.Pixel);
            using var alinhamento=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};
            g.DrawString("E · LOJA",fonte,Brushes.Wheat,new RectangleF(cx-29,326,94,23),alinhamento);
        }
        var portal=new Rectangle(fase.Saida,346,54,84);
        if(visivel.IntersectsWith(Rectangle.Inflate(portal,4,4)))
        {
            using var arco=new Pen(portalAberto?Color.Gold:Color.SlateGray,7);
            using var interior=new SolidBrush(portalAberto?Color.FromArgb(180,30,145,110):Color.FromArgb(185,35,35,50));
            g.FillRectangle(interior,portal);g.DrawRectangle(arco,portal);
        }
        desenharEntidades?.Invoke(g,visivel);
        g.Restore(estado);
        quadros++;
        base.OnPaint(e);
    }
    protected override void Dispose(bool disposing)
    {
        if(disposing){cenario?.Dispose();cenario=null;desenharEntidades=null;}
        base.Dispose(disposing);
    }
}
