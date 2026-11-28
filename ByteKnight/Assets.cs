using System.Drawing.Imaging;
namespace ByteKnight;

internal static class Assets
{
    private static readonly Dictionary<string, Image> cache = new();
    private static readonly Dictionary<(Image,Size), Bitmap> escaladas = new();
    public static Image Get(string name)
    {
        if (!cache.TryGetValue(name, out var image))
        {
            using var original = Image.FromFile(Path.Combine(Application.StartupPath,"assets",name));
            image = new Bitmap(original);
            cache[name] = image;
        }
        return image;
    }
    public static Image Variant(string key, string name, Color cor, bool flip=false)
    {
        if (cache.TryGetValue(key, out var image)) return image;
        var b = new Bitmap(Get(name));
        if (flip) b.RotateFlip(RotateFlipType.RotateNoneFlipX);
        if (cor != Color.Empty)
        {
            for(int y=0;y<b.Height;y++) for(int x=0;x<b.Width;x++)
            {
                Color c=b.GetPixel(x,y);
                if(c.A==0) continue;
                b.SetPixel(x,y,Color.FromArgb(c.A,(c.R*2+cor.R)/3,(c.G*2+cor.G)/3,(c.B*2+cor.B)/3));
            }
        }
        cache[key]=b;
        return b;
    }
    public static Bitmap Escalada(Image origem,Size tamanho)
    {
        var chave=(origem,tamanho);
        if(escaladas.TryGetValue(chave,out var pronta))return pronta;
        var b=new Bitmap(tamanho.Width,tamanho.Height,PixelFormat.Format32bppPArgb);
        using(var g=Graphics.FromImage(b))
        {
            g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode=System.Drawing.Drawing2D.PixelOffsetMode.Half;
            g.DrawImage(origem,new Rectangle(Point.Empty,tamanho));
        }
        escaladas[chave]=b;return b;
    }
    public static void DisposeAll()
    {
        foreach(var i in escaladas.Values)i.Dispose();escaladas.Clear();
        foreach(var i in cache.Values)i.Dispose();cache.Clear();
    }
}
