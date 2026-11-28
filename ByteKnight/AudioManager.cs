using System.Media;
using System.Runtime.InteropServices;
using System.Text;
namespace ByteKnight;

internal static class AudioManager
{
    [DllImport("winmm.dll",CharSet=CharSet.Unicode)]
    private static extern uint mciSendString(string comando,StringBuilder? retorno,int tamanho,IntPtr callback);
    private static readonly Dictionary<string,SoundPlayer> efeitos=new();
    private static readonly System.Windows.Forms.Timer loop=new(){Interval=250};
    private static string? tema;
    private static bool aberto;
    static AudioManager(){loop.Tick+=(s,e)=>{if(aberto&&Consulta("status bkMusic mode")=="stopped")Enviar("play bkMusic from 0");};}
    private static bool Enviar(string cmd)=>mciSendString(cmd,null,0,IntPtr.Zero)==0;
    private static string Consulta(string cmd){var sb=new StringBuilder(128);return mciSendString(cmd,sb,sb.Capacity,IntPtr.Zero)==0?sb.ToString():"";}
    private static string Caminho(string rel)=>Path.Combine(Application.StartupPath,"assets",rel);
    public static void Musica(string nome)
    {
        if(tema==nome&&aberto&&SaveManager.Dados.Opcoes.Musica)return;
        PararMusica();tema=nome;
        if(!SaveManager.Dados.Opcoes.Musica)return;
        string path=Caminho("music/"+nome+".wav");if(!File.Exists(path))return;
        aberto=Enviar($"open \"{path}\" type waveaudio alias bkMusic");
        if(aberto){Enviar("play bkMusic from 0");loop.Start();}
    }
    public static void Aplicar(){if(tema!=null)Musica(tema);if(!SaveManager.Dados.Opcoes.Narracao)PararNarracao();}
    private static void PararMusica(){loop.Stop();if(aberto)Enviar("close bkMusic");aberto=false;}
    public static void Efeito(string nome)
    {
        if(!SaveManager.Dados.Opcoes.Sons)return;
        try
        {
            if(!efeitos.TryGetValue(nome,out var player)){string path=Caminho("sounds/"+nome+".wav");if(!File.Exists(path))return;player=new SoundPlayer(path);player.Load();efeitos[nome]=player;}
            player.Play();
        }
        catch(Exception ex) when(ex is IOException or InvalidOperationException or TimeoutException){}
    }
    public static int Narrar(string nome)
    {
        PararNarracao();if(!SaveManager.Dados.Opcoes.Narracao)return 0;
        string path=Caminho("narration/"+nome+".wav");if(!File.Exists(path))return 0;
        if(!Enviar($"open \"{path}\" type waveaudio alias bkVoice"))return 0;
        Enviar("set bkVoice time format milliseconds");int.TryParse(Consulta("status bkVoice length"),out int ms);
        Enviar("play bkVoice from 0");return ms;
    }
    public static void PararNarracao()=>Enviar("close bkVoice");
    public static void Encerrar(){PararNarracao();PararMusica();loop.Dispose();foreach(var s in efeitos.Values)s.Dispose();efeitos.Clear();}
}
