using System.Text.Json;
namespace ByteKnight;

internal sealed class Preferencias
{
    public Preferencias(){}
    public bool Leve {get;set;}=true;
    public bool TelaCheia {get;set;}=false;
    public bool EfeitosVisuais {get;set;}=false;
    public bool MostrarFps {get;set;}=true;
    public bool Musica {get;set;}=true;
    public bool Sons {get;set;}=true;
    public bool Narracao {get;set;}=true;
}
internal sealed class Progresso
{
    public Progresso(){}
    public int Fase {get;set;}
    public int X {get;set;}=90;
    public int Bits {get;set;}
    public int Pontos {get;set;}
    public int Derrotados {get;set;}
    public bool Checkpoint {get;set;}
    public int[] Mortos {get;set;}=Array.Empty<int>();
    public int[] Coletadas {get;set;}=Array.Empty<int>();
    public int MelhoriasVida {get;set;}
    public int MelhoriasDisparo {get;set;}
    public int MelhoriasDash {get;set;}
}
internal sealed class DadosLocais
{
    public DadosLocais(){}
    public Preferencias Opcoes {get;set;}=new();
    public Progresso? Campanha {get;set;}
    public int Recorde {get;set;}
    public int ReinoMax {get;set;}
    public bool Concluido {get;set;}
}
internal static class SaveManager
{
    private static readonly string pasta=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"ByteKnight");
    private static readonly string caminho=Path.Combine(pasta,"save.json");
    public static DadosLocais Dados {get;private set;}=new();
    public static string? Erro {get;private set;}
    public static void Carregar()
    {
        try
        {
            if(File.Exists(caminho)) Dados=JsonSerializer.Deserialize<DadosLocais>(File.ReadAllText(caminho))??new();
            Dados.Opcoes??=new(); Dados.Recorde=Math.Max(0,Dados.Recorde);Dados.ReinoMax=Math.Clamp(Dados.ReinoMax,0,4);
            var s=Dados.Campanha;
            if(s!=null)
            {
                if(s.Fase<0||s.Fase>=LevelManager.Fases.Length){Dados.Campanha=null;return;}
                var f=LevelManager.Fases[s.Fase];
                s.X=s.Checkpoint?f.Checkpoint-25:90;
                s.Bits=Math.Max(0,s.Bits);s.Pontos=Math.Max(0,s.Pontos);s.Derrotados=Math.Max(0,s.Derrotados);
                s.MelhoriasVida=Math.Clamp(s.MelhoriasVida,0,2);s.MelhoriasDisparo=Math.Clamp(s.MelhoriasDisparo,0,2);s.MelhoriasDash=Math.Clamp(s.MelhoriasDash,0,2);
                s.Mortos=(s.Mortos??Array.Empty<int>()).Where(i=>i>=0&&i<f.Inimigos.Length).Distinct().ToArray();
                s.Coletadas=(s.Coletadas??Array.Empty<int>()).Where(i=>i>=0&&i<f.Moedas.Length).Distinct().ToArray();
            }
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or JsonException or NotSupportedException){Dados=new();Erro="Não foi possível ler o salvamento.";}
    }
    public static void Gravar()
    {
        try{Directory.CreateDirectory(pasta);File.WriteAllText(caminho+".tmp",JsonSerializer.Serialize(Dados,new JsonSerializerOptions{WriteIndented=true}));File.Move(caminho+".tmp",caminho,true);Erro=null;}
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or NotSupportedException){Erro="Não foi possível salvar no disco.";}
    }
    public static void Registrar(int pontos){if(pontos>Dados.Recorde){Dados.Recorde=pontos;Gravar();}}
}
