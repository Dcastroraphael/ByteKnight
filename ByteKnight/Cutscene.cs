using System.Diagnostics;
using System.Drawing.Drawing2D;
namespace ByteKnight;

internal record Cena(string Titulo,string Texto,string Imagem,string Voz,int Reino=-1,int Duracao=6000);
internal static class Historia
{
    public static readonly string[] Temas={"forest","cave","village","fortress","boss"};
    public static readonly string[] Frases={"Sob as árvores esquecidas, a última centelha ainda resiste. Encontre a passagem para as profundezas.","Cristais guardam a memória dos reinos. Atravesse os abismos e não deixe a escuridão alcançar você.","A vila perdeu sua voz. Os guardiões que antes a protegiam agora servem à corrupção.","Aqui caiu a antiga ordem. Atravesse as muralhas e descubra o caminho até a origem da ruína.","O Núcleo ainda pulsa. Enfrente seu guardião e devolva a luz aos cinco reinos."};
    public static readonly Cena[] Intro={
        new("I · A LUZ","Há muito tempo, cinco reinos prosperavam sob a luz de uma energia ancestral conhecida como BITS.","cutscenes/intro1.png","intro1"),
        new("II · A RUPTURA","Mas o Núcleo foi corrompido. A energia que sustentava a vida tornou-se a origem de sua ruína.","cutscenes/intro2.png","intro2"),
        new("III · A QUEDA","As cidades silenciaram, os guardiões perderam a razão e a antiga ordem dos cavaleiros desapareceu.","cutscenes/intro3.png","intro3"),
        new("IV · O ÚLTIMO CAVALEIRO","Um cavaleiro permaneceu. Seu caminho pelos cinco reinos decidirá se a luz poderá retornar.","cutscenes/intro4.png","intro4")};
    public static Cena Reino(int i)=>new($"CAPÍTULO {i+1} · {LevelManager.Fases[i].Nome.ToUpperInvariant()}",Frases[i],$"backgrounds/reino{i+1}.png",$"reino{i+1}",i,7000);
    public static Cena Final=>new("EPÍLOGO · UMA NOVA LUZ","O guardião caiu. Os fragmentos voltaram a brilhar. Pela primeira vez em eras, os cinco reinos puderam respirar novamente.","cutscenes/final.png","final",4,8000);
    public static void Exibir(Form owner,params Cena[] cenas)
    {
        AudioManager.Musica("story");using var f=new Cutscene(cenas);
        if(SaveManager.Dados.Opcoes.TelaCheia){f.FormBorderStyle=FormBorderStyle.None;f.StartPosition=FormStartPosition.Manual;f.Bounds=Screen.FromControl(owner).Bounds;}
        f.ShowDialog(owner);
    }
}
internal sealed class Cutscene : Form
{
    private readonly Cena[] cenas;
    private readonly Stopwatch clock=new();
    private readonly System.Windows.Forms.Timer tick=new(){Interval=50};
    private readonly Font titulo=new("Segoe UI",22,FontStyle.Bold), texto=new("Segoe UI",15), pequeno=new("Segoe UI",10,FontStyle.Bold);
    private int indice,duracao;
    public Cutscene(Cena[] cenas)
    {
        this.cenas=cenas;ClientSize=new Size(900,510);AutoScaleMode=AutoScaleMode.None;StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;DoubleBuffered=true;KeyPreview=true;BackColor=Color.FromArgb(13,16,24);Text="ByteKnight | Crônicas";
        Shown+=(s,e)=>{Iniciar();tick.Start();};tick.Tick+=(s,e)=>{if(clock.ElapsedMilliseconds>=duracao)Proxima();else Invalidate();};
        KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape){e.SuppressKeyPress=true;Close();}else if(e.KeyCode is Keys.Space or Keys.Enter){e.SuppressKeyPress=true;Proxima();}};
        MouseClick+=(s,e)=>Proxima();FormClosed+=(s,e)=>{tick.Stop();AudioManager.PararNarracao();};
    }
    private void Iniciar(){duracao=Math.Max(cenas[indice].Duracao,AudioManager.Narrar(cenas[indice].Voz)+400);clock.Restart();Invalidate();}
    private void Proxima(){if(++indice>=cenas.Length){indice=cenas.Length-1;Close();return;}Iniciar();}
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);var g=e.Graphics;var c=cenas[indice];g.Clear(BackColor);
        float escala=Math.Min(ClientSize.Width/900f,ClientSize.Height/510f);
        var estado=g.Save();g.TranslateTransform((ClientSize.Width-900*escala)/2,(ClientSize.Height-510*escala)/2);g.ScaleTransform(escala,escala);
        g.InterpolationMode=InterpolationMode.NearestNeighbor;g.PixelOffsetMode=PixelOffsetMode.Half;
        var art=Assets.Get(c.Imagem);g.DrawImage(art,new Rectangle(0,0,900,325));
        double elapsed=clock.ElapsedMilliseconds;int fade=(int)(255*Math.Clamp(Math.Max(1-elapsed/450,(elapsed-duracao+450)/450),0,1));
        if(fade>0){using var sombra=new SolidBrush(Color.FromArgb(fade,13,16,24));g.FillRectangle(sombra,0,0,900,325);}
        if(c.Reino>=0)DesenharMapa(g,c.Reino);
        g.DrawString(c.Titulo,titulo,Brushes.Wheat,new RectangleF(30,335,840,45));
        g.DrawString(c.Texto,texto,Brushes.WhiteSmoke,new RectangleF(32,383,836,78));
        g.DrawString("ESPAÇO / CLIQUE: AVANÇAR     ESC: PULAR",pequeno,Brushes.Silver,30,478);
        g.FillRectangle(Brushes.DarkSlateGray,0,505,900,5);g.FillRectangle(Brushes.Goldenrod,0,505,(int)(900*Math.Clamp(elapsed/duracao,0,1)),5);g.Restore(estado);
    }
    private void DesenharMapa(Graphics g,int reino)
    {
        var rect=new Rectangle(515,15,365,230);g.DrawImage(Assets.Get("cutscenes/mapa.png"),rect);
        Point[] pontos={new(575,195),new(650,115),new(705,180),new(773,113),new(832,65)};
        using var trilha=new Pen(Color.FromArgb(111,83,58),3){DashStyle=DashStyle.Dash};
        using var ouro=new Pen(Color.Gold,3);using var centro=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};g.DrawLines(trilha,pontos);
        for(int i=0;i<reino;i++)g.DrawLine(ouro,pontos[i],pontos[i+1]);
        for(int i=0;i<pontos.Length;i++)
        {
            var p=pontos[i];g.FillEllipse(i<=reino?Brushes.Goldenrod:Brushes.DimGray,p.X-11,p.Y-11,22,22);
            if(i==reino)g.DrawEllipse(Pens.White,p.X-14,p.Y-14,28,28);
            g.DrawString((i+1).ToString(),pequeno,Brushes.White,new RectangleF(p.X-11,p.Y-11,22,22),centro);
        }
        using var tinta=new SolidBrush(Color.FromArgb(75,51,35));g.DrawString($"REINOS · {reino+1}/5",pequeno,tinta,new RectangleF(525,20,345,20),centro);
    }
    protected override void Dispose(bool disposing){if(disposing){tick.Dispose();titulo.Dispose();texto.Dispose();pequeno.Dispose();}base.Dispose(disposing);}
}
