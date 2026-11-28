using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace ByteKnight;

public partial class Game : Form
{
    private const int ViewWidth=960, ViewHeight=480, HudHeight=60, MaxVidas=3;
    private const int Velocidade=7, ForcaPulo=-20, Gravidade=1, Invulnerabilidade=90;
    private const int Cooldown=280;
    // O Timer acorda a UI; a simulação usa passos fixos de 16 ms.
    private const int PassoMs=16, MaxPassos=5;
    private readonly System.Windows.Forms.Timer relogio=new(){Interval=15};
    private readonly Stopwatch tempo= new();
    private readonly HashSet<Keys> teclas=new();
    private readonly WorldPanel mundo=new();
    private readonly Label hud=new(), dica=new(), medidor=new();
    private readonly BossBar barraBoss=new();
    private readonly bool continuarSalvo;
    private readonly List<Particula> particulas=new(80);
    private readonly Random aleatorio=new();
    private int melhoriasVida,melhoriasDisparo,melhoriasDash,dashTicks,ataqueTicks;
    private long ultimoDash=-10000,ultimoAtaque=-10000;
    private int MaxVidaAtual=>MaxVidas+melhoriasVida;
    private bool efeitosVisuais,telaCheia;
    private bool andando;
    private (int vidas,int max,int bits,int pontos,int fase,int inimigos,int boss,int maxBoss) hudAnterior=(-1,-1,-1,-1,-1,-1,-1,-1);
    private readonly HashSet<int> segredosRevelados=new();
    private string dicaNormal="";
    private Image? imagemAnimada;
    private struct Particula { public float X,Y,Vx,Vy; public int Vida; public Color Cor; }
    private readonly List<Enemy> inimigos=new();
    private readonly Dictionary<int,PictureBox> moedas=new();
    private readonly List<Bullet> hostis=new();
    private readonly HashSet<int> mortos=new(), coletadas=new();
    private readonly List<int> moedasRemover=new();
    private double anteriorMs, acumuladoMs, ultimoQuadroMs, ultimaAmostraMs;
    private long tempoSimulado;
    private int epoca, passosAmostra;
    private bool modoLeve=true, diagnostico=true;
    private double fpsMedido, upsMedido;
    private bool amostraDisponivel;
    private Player jogador=null!;
    private LevelData Fase=>LevelManager.Fases[indiceFase];
    private int indiceFase,vidas=MaxVidas,bits,pontos,derrotados,velocidadeY,invencivel;
    private long ultimoDisparo=-10000;
    private bool noChao,fim,pausado,carregado,checkpoint,portalAvisado;
    private int avisoTicks;
    private string aviso="";
    private Progresso salvo=null!;

    public Game():this(false){}
    internal Game(bool continuar)
    {
        continuarSalvo=continuar;
        InitializeComponent();
        AutoScaleMode=AutoScaleMode.None;
        WindowState=FormWindowState.Normal;
        FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        ClientSize=new Size(ViewWidth,HudHeight+ViewHeight);
        StartPosition=FormStartPosition.CenterScreen;
        Text="ByteKnight | A Lenda do Código";
        KeyPreview=true; DoubleBuffered=true;
        KeyDown+=Game_KeyDown; KeyUp+=Game_KeyUp;
        Deactivate+=(s,e)=>teclas.Clear();
        Resize+=(s,e)=>{if(carregado)AjustarLayout();};
        Shown+=(s,e)=>IniciarPartida();
        FormClosed+=(s,e)=>
        {
            relogio.Stop();relogio.Dispose();tempo.Stop();
            if(jogador!=null){LimparDisparos();jogador.Dispose();}
            foreach(var en in inimigos)en.Dispose();inimigos.Clear();
            foreach(var m in moedas.Values)m.Dispose();moedas.Clear();
            SaveManager.Registrar(pontos);
        };
        relogio.Tick+=Atualizar;
    }
    private void Game_Load(object sender,EventArgs e)
    {
        if(carregado)return; carregado=true;
        BackColor=Color.FromArgb(19,23,34);
        hud.SetBounds(12,4,ViewWidth-24,29);
        hud.ForeColor=Color.Gold;hud.Font=new Font("Segoe UI",12,FontStyle.Bold);
        dica.SetBounds(12,33,ViewWidth-264,24);dica.ForeColor=Color.Gainsboro;dica.Font=new Font("Segoe UI",10);
        dica.AutoEllipsis=true;
        medidor.SetBounds(ViewWidth-252,33,240,24);
        medidor.ForeColor=Color.LightGreen;medidor.Font=new Font("Segoe UI",10,FontStyle.Bold);
        medidor.TextAlign=ContentAlignment.MiddleRight;
        mundo.SetBounds(0,HudHeight,ViewWidth,ViewHeight);
        Controls.Add(mundo);Controls.Add(hud);Controls.Add(dica);Controls.Add(medidor);
        barraBoss.SetBounds(300,HudHeight+8,360,24);Controls.Add(barraBoss);barraBoss.BringToFront();barraBoss.Visible=false;
        AplicarOpcoes();AjustarLayout();
        jogador=new Player();mundo.ConfigurarDesenho(DesenharEntidades);
    }
    private void IniciarPartida()
    {
        pausado=true;
        if(continuarSalvo&&SaveManager.Dados.Campanha is Progresso p)
        {indiceFase=p.Fase;salvo=p;RestaurarCheckpoint();vidas=MaxVidaAtual;}
        else
        {
            Historia.Exibir(this,Historia.Intro);IniciarFase(0);Historia.Exibir(this,Historia.Reino(0));
        }
        AudioManager.Musica(Historia.Temas[indiceFase]);pausado=false;AtualizarHUD();Retomar();
    }
    private void IniciarFase(int indice)
    {
        indiceFase=indice;vidas=MaxVidaAtual;checkpoint=false; CheckpointSnapshot(90,false,true);
        RestaurarCheckpoint();Persistir();
        Avisar($"Fase {indice+1}: {Fase.Nome}. {Fase.Dica}",260);
    }
    private void CheckpointSnapshot(int x,bool ativo,bool novaFase=false)
    {
        salvo=new Progresso{Fase=indiceFase,X=x,Bits=bits,Pontos=pontos,Derrotados=derrotados,Checkpoint=ativo,
            Mortos=novaFase?Array.Empty<int>():mortos.ToArray(),Coletadas=novaFase?Array.Empty<int>():coletadas.ToArray(),
            MelhoriasVida=melhoriasVida,MelhoriasDisparo=melhoriasDisparo,MelhoriasDash=melhoriasDash};
    }
    private void Persistir()
    {
        var d=SaveManager.Dados;d.Campanha=salvo;d.ReinoMax=Math.Max(d.ReinoMax,indiceFase);d.Recorde=Math.Max(d.Recorde,pontos);SaveManager.Gravar();
        if(SaveManager.Erro!=null)Avisar(SaveManager.Erro,260);
    }
    private void AplicarOpcoes()
    {
        var o=SaveManager.Dados.Opcoes;modoLeve=o.Leve;diagnostico=o.MostrarFps;efeitosVisuais=o.EfeitosVisuais;DefinirTelaCheia(o.TelaCheia);AtualizarMedidor();AudioManager.Aplicar();
    }
    private void DefinirTelaCheia(bool ativar)
    {
        if(telaCheia==ativar)return;
        var monitor=Screen.FromControl(this);
        telaCheia=ativar;
        SuspendLayout();
        WindowState=FormWindowState.Normal;
        StartPosition=FormStartPosition.Manual;
        if(ativar)
        {
            FormBorderStyle=FormBorderStyle.None;
            Bounds=monitor.Bounds;
        }
        else
        {
            FormBorderStyle=FormBorderStyle.FixedSingle;
            ClientSize=new Size(ViewWidth,HudHeight+ViewHeight);
            var area=monitor.WorkingArea;
            Location=new Point(area.Left+(area.Width-Width)/2,area.Top+(area.Height-Height)/2);
        }
        ResumeLayout(false);AjustarLayout();
    }
    private void AjustarLayout()
    {
        if(!carregado||ClientSize.Width<=0||ClientSize.Height<=0)return;
        double escala=Math.Min(ClientSize.Width/(double)ViewWidth,ClientSize.Height/(double)(ViewHeight+HudHeight));
        int w=Math.Max(1,(int)Math.Round(ViewWidth*escala));
        int h=Math.Max(1,(int)Math.Round((ViewHeight+HudHeight)*escala));
        int x=(ClientSize.Width-w)/2,y=(ClientSize.Height-h)/2;
        int S(int valor)=>(int)Math.Round(valor*escala);
        hud.SetBounds(x+S(12),y+S(4),Math.Max(1,w-S(24)),Math.Max(1,S(29)));
        dica.SetBounds(x+S(12),y+S(33),Math.Max(1,w-S(diagnostico?264:24)),Math.Max(1,S(24)));
        medidor.SetBounds(x+w-S(252),y+S(33),Math.Max(1,S(240)),Math.Max(1,S(24)));
        mundo.SetBounds(x,y+S(HudHeight),w,Math.Max(1,h-S(HudHeight)));
        barraBoss.SetBounds(x+S(300),y+S(HudHeight+8),Math.Max(1,S(360)),Math.Max(1,S(24)));
    }
    private static void Remover(Control c)=>c.Dispose();
    private void LimparDisparos()
    {
        foreach(var b in jogador.balas)Remover(b);jogador.balas.Clear();
        foreach(var b in hostis)Remover(b);hostis.Clear();
    }
    private Enemy CriarEnemy(int id,SpawnEnemy s)=>s.Tipo switch
    {
        TipoEnemy.Rapido=>new EnemyRapido(id,s),TipoEnemy.Tank=>new EnemyTank(id,s),
        TipoEnemy.Atirador=>new EnemyAtirador(id,s),TipoEnemy.Chefe=>new Boss(id,s),_=>new Enemy(id,s)
    };
    private void RestaurarCheckpoint()
    {
        epoca++;acumuladoMs=0;
        LimparDisparos();
        foreach(var en in inimigos)Remover(en);inimigos.Clear();
        foreach(var m in moedas.Values)Remover(m);moedas.Clear();
        mortos.Clear();mortos.UnionWith(salvo.Mortos);coletadas.Clear();coletadas.UnionWith(salvo.Coletadas);
        bits=salvo.Bits;pontos=salvo.Pontos;derrotados=salvo.Derrotados;checkpoint=salvo.Checkpoint;
        melhoriasVida=salvo.MelhoriasVida;melhoriasDisparo=salvo.MelhoriasDisparo;melhoriasDash=salvo.MelhoriasDash;
        segredosRevelados.Clear();dicaNormal=$"{Fase.Nome} | W pulo · Espaço tiro · Shift dash · F espada · E loja · Esc pausa · F11 tela cheia";particulas.Clear();dashTicks=ataqueTicks=0;ultimoDash=ultimoAtaque=-10000;andando=false;imagemAnimada=null;
        mundo.DefinirFase(Fase);
        for(int i=0;i<Fase.Inimigos.Length;i++)if(!mortos.Contains(i))
        {var en=CriarEnemy(i,Fase.Inimigos[i]);inimigos.Add(en);}
        for(int i=0;i<Fase.Moedas.Length;i++)if(!coletadas.Contains(i))
        {
            var m=new PictureBox{Size=new Size(32,32),Location=Fase.Moedas[i],BackColor=Color.Transparent,
                SizeMode=PictureBoxSizeMode.StretchImage,Image=Assets.Get("moeda.png"),TabStop=false};
            if(i>=Fase.Moedas.Length-2)m.Visible=false;
            moedas[i]=m;
        }
        jogador.Location=new Point(salvo.X,430-jogador.Height);jogador.OlharPara(1);
        jogador.Visible=true;velocidadeY=0;noChao=true;invencivel=60;
        ultimoDisparo=-10000;teclas.Clear();portalAvisado=false;
        AtualizarCamera();mundo.DefinirMarcadores(checkpoint,inimigos.Count==0);mundo.Invalidate();AtualizarHUD();
    }
    protected override bool ProcessDialogKey(Keys keyData)
    {
        Keys k=keyData & Keys.KeyCode;
        if(carregado&&!fim&&!pausado && (k is Keys.Left or Keys.Right or Keys.Up))
        { Game_KeyDown(this,new KeyEventArgs(k));return true; }
        return base.ProcessDialogKey(keyData);
    }
    private void Game_KeyDown(object? sender,KeyEventArgs e)
    {
        if(!carregado||fim||pausado)return;
        bool nova=teclas.Add(e.KeyCode);
        if(e.KeyCode==Keys.Escape&&nova){e.Handled=true;Pausar();return;}
        if(e.KeyCode==Keys.F11&&nova){DefinirTelaCheia(!telaCheia);SaveManager.Dados.Opcoes.TelaCheia=telaCheia;SaveManager.Gravar();e.SuppressKeyPress=true;return;}
        if(e.KeyCode==Keys.F2&&nova){modoLeve=!modoLeve;SaveManager.Dados.Opcoes.Leve=modoLeve;SaveManager.Gravar();ReiniciarAmostra();Avisar(modoLeve?"Modo leve: até 30 FPS":"Modo fluido: até 60 FPS");e.Handled=true;return;}
        if(e.KeyCode==Keys.F3&&nova){diagnostico=!diagnostico;SaveManager.Dados.Opcoes.MostrarFps=diagnostico;SaveManager.Gravar();AtualizarMedidor();e.Handled=true;return;}
        if(e.KeyCode==Keys.M&&nova){var o=SaveManager.Dados.Opcoes;o.Sons=!o.Sons;SaveManager.Gravar();Avisar(o.Sons?"Efeitos sonoros ligados":"Efeitos sonoros desligados");}
        if(e.KeyCode==Keys.ShiftKey&&nova&&tempoSimulado-ultimoDash>=900-melhoriasDash*150){ultimoDash=tempoSimulado;dashTicks=8;AudioManager.Efeito("dash");}
        if(e.KeyCode==Keys.F&&nova&&tempoSimulado-ultimoAtaque>=450){ultimoAtaque=tempoSimulado;ataqueTicks=10;Golpe();}
        if(e.KeyCode==Keys.E&&nova){if(checkpoint&&PertoDoSantuario()){e.SuppressKeyPress=true;AbrirLoja();return;}Avisar("Ative e aproxime-se do santuário para comprar melhorias.");}
        if(e.KeyCode is Keys.A or Keys.D or Keys.Left or Keys.Right or Keys.W or Keys.Up or Keys.Space or Keys.M)
            e.Handled=true;
        if(nova&&(e.KeyCode is Keys.W or Keys.Up)&&noChao){velocidadeY=ForcaPulo;noChao=false;}
    }
    private void Game_KeyUp(object? sender,KeyEventArgs e){teclas.Remove(e.KeyCode);}
    private bool Pressionada(Keys a,Keys b)=>teclas.Contains(a)||teclas.Contains(b);
    private void Atualizar(object? sender,EventArgs e)
    {
        if(fim||pausado||!carregado||IsDisposed)return;
        double agora=tempo.Elapsed.TotalMilliseconds;
        acumuladoMs+=Math.Clamp(agora-anteriorMs,0,PassoMs*MaxPassos);
        anteriorMs=agora;
        int geracao=epoca;
        int passos=0;
        while(acumuladoMs>=PassoMs&&passos<MaxPassos)
        {
            acumuladoMs-=PassoMs;tempoSimulado+=PassoMs;passos++;passosAmostra++;
            SimularPasso();
            // Uma mudança de fase, checkpoint ou diálogo invalida a atualização antiga.
            if(IsDisposed||fim||pausado||geracao!=epoca)return;
        }
        double intervalo=modoLeve?1000.0/30:1000.0/60;
        if(agora-ultimoQuadroMs>=intervalo)
        {
            // Mantém a cadência média sem solicitar quadros atrasados em sequência.
            ultimoQuadroMs+=Math.Floor((agora-ultimoQuadroMs)/intervalo)*intervalo;
            AtualizarCamera();AtualizarHUD();mundo.Invalidate();
        }
        if(agora-ultimaAmostraMs>=1000)
        {
            double segundos=(agora-ultimaAmostraMs)/1000;
            int quadros=mundo.ConsumirQuadros();
            fpsMedido=quadros/segundos;upsMedido=passosAmostra/segundos;amostraDisponivel=true;
            AtualizarMedidor();
            passosAmostra=0;ultimaAmostraMs=agora;
        }
    }
    private void SimularPasso()
    {
        int dx=(Pressionada(Keys.D,Keys.Right)?Velocidade:0)-(Pressionada(Keys.A,Keys.Left)?Velocidade:0);
        if(dx!=0)jogador.OlharPara(dx);
        if(dashTicks>0){dx=jogador.Direcao*17;dashTicks--;if(efeitosVisuais&&dashTicks%2==0)Explodir(jogador.Left+48,jogador.Bottom-24,Color.LightSkyBlue,3);}
        andando=dx!=0;
        if(dx!=0)jogador.Left=Math.Clamp(jogador.Left+dx,0,Fase.Largura-jogador.Width);
        if(ataqueTicks>0)ataqueTicks--;AtualizarParticulas();
        int antes=jogador.Bottom;
        velocidadeY=Math.Min(velocidadeY+Gravidade,24);jogador.Top+=velocidadeY;noChao=false;
        if(velocidadeY>=0)
        {
            int piso=int.MaxValue;
            foreach(var p in Fase.Plataformas)
                if(jogador.Right-17>p.Left&&jogador.Left+20<p.Right&&antes<=p.Top&&jogador.Bottom>=p.Top)
                    piso=Math.Min(piso,p.Top);
            if(piso!=int.MaxValue){jogador.Top=piso-jogador.Height;velocidadeY=0;noChao=true;}
        }
        if(jogador.Top>ViewHeight+20){PerderVida(true);return;}
        if(invencivel>0){invencivel--;jogador.Visible=invencivel==0||((invencivel/5)%2==0);}
        if(teclas.Contains(Keys.Space)&&tempoSimulado-ultimoDisparo>=Cooldown-melhoriasDisparo*40)
        {
            ultimoDisparo=tempoSimulado;
            jogador.Atirar();AudioManager.Efeito("shot");
        }
        if(invencivel==0){foreach(var a in LevelManager.Armadilhas[indiceFase])if(a.IntersectsWith(jogador.Hitbox)){if(PerderVida(false))return;break;}}
        if(AtualizarInimigos())return;
        if(Timer_Tick())return;
        VerificarMoedas();if(VerificarCheckpoint())return;
        if(inimigos.Count==0&&!portalAvisado){portalAvisado=true;mundo.DefinirMarcadores(checkpoint,true);Avisar("Portal aberto! Siga até a saída dourada.",180);}
        if(inimigos.Count==0&&jogador.Hitbox.IntersectsWith(new Rectangle(Fase.Saida,346,54,84)))
        {
            if(indiceFase==LevelManager.Fases.Length-1){Encerrar(true);return;}
            Parar();pausado=true;IniciarFase(indiceFase+1);Historia.Exibir(this,Historia.Reino(indiceFase));AudioManager.Musica(Historia.Temas[indiceFase]);pausado=false;Retomar();return;
        }
        if(avisoTicks>0)avisoTicks--;
    }
    private bool AtualizarInimigos()
    {
        foreach(var en in inimigos)
        {
            if(Math.Abs(en.Left-jogador.Left)>ViewWidth+250)continue;
            en.Mover(jogador);
            if(en.Atirador&&Math.Abs(en.Left-jogador.Left)<600&&--en.EsperaTiro<=0)
            {
                int d=jogador.Left<en.Left?-1:1;
                var b=new Bullet(d>0?en.Right:en.Left-34,en.Bottom-48,d,true,en is Boss?6:7);
                hostis.Add(b);en.EsperaTiro=en.IntervaloTiro;
            }
            if(invencivel==0&&jogador.Hitbox.IntersectsWith(en.Hitbox)&&PerderVida(false))return true;
        }
        return false;
    }
    // Percorre a lista ao contrário, move o projétil e testa o trajeto inteiro.
    private bool Timer_Tick()
    {
        for(int i=jogador.balas.Count-1;i>=0;i--)
        {
            var bala=jogador.balas[i];bala.Mover();bool acertou=false;
            // A ordem espacial impede um tiro de atravessar o inimigo mais próximo.
            Enemy? alvo=null;
            int melhor=int.MaxValue;
            foreach(var en in inimigos)
            {
                if(!bala.Trajeto.IntersectsWith(en.Hitbox))continue;
                int ordem=bala.Direcao>0?en.Left:-en.Right;
                if(ordem<melhor){melhor=ordem;alvo=en;}
            }
            if(alvo!=null)
            {
                acertou=true;
                Acertar(alvo,1);
            }
            if(acertou||bala.SaiuDaTela(Fase.Largura)||Math.Abs(bala.Left-jogador.Left)>ViewWidth+200)
            {jogador.balas.RemoveAt(i);Remover(bala);}
        }
        for(int i=hostis.Count-1;i>=0;i--)
        {
            var b=hostis[i];b.Mover();bool acertou=b.Trajeto.IntersectsWith(jogador.Hitbox);
            if(acertou||b.SaiuDaTela(Fase.Largura)||Math.Abs(b.Left-jogador.Left)>ViewWidth+200){hostis.RemoveAt(i);Remover(b);}
            if(acertou&&invencivel==0&&PerderVida(false))return true;
        }
        return false;
    }
    private void VerificarMoedas()
    {
        moedasRemover.Clear();
        var hit=jogador.Hitbox;
        foreach(var par in moedas)
        {
            var m=par.Value;
            if(par.Key>=Fase.Moedas.Length-2&&!segredosRevelados.Contains(par.Key))
            {
                if(Math.Abs(m.Left-jogador.Left)>140||Math.Abs(m.Top-jogador.Top)>110)continue;
                segredosRevelados.Add(par.Key);m.Visible=true;Avisar("Segredo encontrado! BITS escondidos.",120);
            }
            if(hit.IntersectsWith(m.Bounds))moedasRemover.Add(par.Key);
        }
        foreach(int id in moedasRemover)
        {
            var m=moedas[id];Explodir(m.Left+16,m.Top+16,Color.Gold,5);coletadas.Add(id);moedas.Remove(id);Remover(m);bits++;pontos+=25;AudioManager.Efeito("coin");
        }
    }
    private bool PertoDoSantuario()=>Math.Abs(jogador.Left+jogador.Width/2-Fase.Checkpoint)<=120;
    private bool VerificarCheckpoint()
    {
        if(checkpoint||jogador.Hitbox.Right<=Fase.Checkpoint-12||jogador.Hitbox.Left>=Fase.Checkpoint+36)return false;
        checkpoint=true;CheckpointSnapshot(Fase.Checkpoint-25,true);Persistir();
        mundo.DefinirMarcadores(true,inimigos.Count==0);Avisar("Checkpoint salvo! E reabre a loja do santuário.",240);AudioManager.Efeito("checkpoint");
        AbrirLoja();return true;
    }
    private bool PerderVida(bool queda)
    {
        vidas--;AudioManager.Efeito("hit");Explodir(jogador.Left+48,jogador.Top+45,Color.OrangeRed,12);invencivel=Invulnerabilidade;
        if(vidas<=0){Encerrar(false);return true;}
        if(queda){RestaurarCheckpoint();Avisar("Você caiu! Voltando ao último ponto seguro.");return true;}
        else {Avisar("Você perdeu uma vida.",80);}
        AtualizarHUD();return false;
    }
    private void AtualizarCamera()=>mundo.DefinirCamera(Math.Clamp(jogador.Left-ViewWidth/3,0,Fase.Largura-ViewWidth));
    private void DesenharEntidades(Graphics g,Rectangle visivel)
    {
        // Ordem equivalente: inimigos, moedas, jogador, projéteis.
        foreach(var en in inimigos)DesenharSprite(g,visivel,en);
        foreach(var m in moedas.Values)DesenharSprite(g,visivel,m);
        DesenharJogador(g,visivel);
        if(ataqueTicks>0&&jogador.Visible){var hit=AlcanceGolpe();using var pen=new Pen(Color.FromArgb(190,255,225,150),4);g.DrawArc(pen,hit,jogador.Direcao>0?-80:100,160);}
        if(efeitosVisuais)foreach(var p in particulas){if(!visivel.Contains((int)p.X,(int)p.Y))continue;var b=p.Cor==Color.Gold?Brushes.Gold:p.Cor==Color.OrangeRed?Brushes.OrangeRed:Brushes.LightSkyBlue;g.FillRectangle(b,p.X,p.Y,4,4);}
        foreach(var b in jogador.balas)DesenharSprite(g,visivel,b);
        foreach(var b in hostis)DesenharSprite(g,visivel,b);
    }
    private static void DesenharSprite(Graphics g,Rectangle visivel,PictureBox sprite)
    {
        if(!sprite.Visible||sprite.Image==null||!visivel.IntersectsWith(sprite.Bounds))return;
        var imagem=Assets.Escalada(sprite.Image,sprite.Size);
        g.DrawImage(imagem,sprite.Bounds,0,0,imagem.Width,imagem.Height,GraphicsUnit.Pixel);
    }
    private void AtualizarHUD()
    {
        Boss? boss=null;foreach(var en in inimigos)if(en is Boss b){boss=b;break;}
        var estado=(vidas,MaxVidaAtual,bits,pontos,indiceFase,inimigos.Count,boss?.Vida??0,boss?.VidaMax??0);
        if(estado!=hudAnterior)
        {
            hudAnterior=estado;
            string extra=boss!=null?$"   |   BOSS {boss.Vida}/{boss.VidaMax}":$"   |   Inimigos: {inimigos.Count}";
            hud.Text=$"VIDAS {vidas}/{MaxVidaAtual}    BITS {bits:000}    PONTOS {pontos:00000}    FASE {indiceFase+1}/{LevelManager.Fases.Length}{extra}";
            barraBoss.Definir(boss?.Vida??0,boss?.VidaMax??0);
        }
        string mensagem=avisoTicks>0?aviso:dicaNormal;
        if(dica.Text!=mensagem)dica.Text=mensagem;
    }
    private void AtualizarMedidor()
    {
        medidor.Visible=diagnostico;
        AjustarLayout();
        if(!diagnostico){Text="ByteKnight | A Lenda do Código";return;}
        int alvo=modoLeve?30:60;
        string leitura=amostraDisponivel?$"{fpsMedido:0} FPS | {upsMedido:0} UPS":"Medindo...";
        string linha=$"{leitura} | Alvo {alvo}";
        if(medidor.Text!=linha)medidor.Text=linha;
        string titulo=$"ByteKnight | {linha}";
        if(Text!=titulo)Text=titulo;
    }
    private void ReiniciarAmostra()
    {
        ultimaAmostraMs=tempo.Elapsed.TotalMilliseconds;
        passosAmostra=0;mundo.ConsumirQuadros();amostraDisponivel=false;
        AtualizarMedidor();
    }
    private void Avisar(string mensagem,int ticks=140){aviso=mensagem;avisoTicks=ticks;}
    private Rectangle AlcanceGolpe()=>new Rectangle(jogador.Direcao>0?jogador.Right-22:jogador.Left-48,jogador.Top+24,70,70);
    private void Golpe()
    {
        AudioManager.Efeito("sword");var hit=AlcanceGolpe();
        for(int i=inimigos.Count-1;i>=0;i--)if(hit.IntersectsWith(inimigos[i].Hitbox))Acertar(inimigos[i],1);
    }
    private void Acertar(Enemy alvo,int dano)
    {
        Explodir(alvo.Left+alvo.Width/2,alvo.Top+alvo.Height/2,Color.Gold,9);AudioManager.Efeito("hit");
        if(alvo.ReceberDano(dano)){mortos.Add(alvo.Id);pontos+=alvo.Pontos;derrotados++;inimigos.Remove(alvo);Remover(alvo);}
        else Avisar($"{(alvo is Boss?"Guardião":"Inimigo")} atingido: {alvo.Vida}/{alvo.VidaMax} HP",35);
    }
    private void Explodir(int x,int y,Color cor,int n)
    {
        if(!efeitosVisuais)return;
        for(int i=0;i<n&&particulas.Count<80;i++)particulas.Add(new Particula{X=x,Y=y,Vx=(float)(aleatorio.NextDouble()*6-3),Vy=(float)(-aleatorio.NextDouble()*4),Vida=18+aleatorio.Next(10),Cor=cor});
    }
    private void AtualizarParticulas()
    {
        for(int i=particulas.Count-1;i>=0;i--){var p=particulas[i];if(--p.Vida<=0){particulas[i]=particulas[^1];particulas.RemoveAt(particulas.Count-1);}else{p.X+=p.Vx;p.Y+=p.Vy;p.Vy+=.22f;particulas[i]=p;}}
    }
    private void DesenharJogador(Graphics g,Rectangle visivel)
    {
        if(!jogador.Visible||!visivel.IntersectsWith(jogador.Bounds))return;
        string nome=ataqueTicks>0?"sprites/attack.png":!noChao?"sprites/jump.png":andando?($"sprites/walk{1+(tempoSimulado/120)%2}.png"):"cavaleiro.png";
        imagemAnimada=jogador.Direcao>0?Assets.Get(nome):Assets.Variant(nome+"-left",nome,Color.Empty,true);
        var img=Assets.Escalada(imagemAnimada,jogador.Size);g.DrawImage(img,jogador.Bounds,0,0,img.Width,img.Height,GraphicsUnit.Pixel);
    }
    private void AbrirLoja()
    {
        pausado=true;Parar();AtualizarHUD();
        using var loja=new TelaLoja(Comprar,()=> (bits,melhoriasVida,melhoriasDisparo,melhoriasDash));
        loja.ShowDialog(this);pausado=false;AtualizarHUD();Retomar();
    }
    private bool Comprar(int id)
    {
        int custo=id==0?6:id==1?5:4;int nivel=id==0?melhoriasVida:id==1?melhoriasDisparo:melhoriasDash;
        if(bits<custo||nivel>=2)return false;
        bits-=custo;if(id==0){melhoriasVida++;vidas=Math.Min(MaxVidaAtual,vidas+1);}else if(id==1)melhoriasDisparo++;else melhoriasDash++;
        CheckpointSnapshot(Fase.Checkpoint-25,true);Persistir();AudioManager.Efeito("coin");Avisar("Melhoria comprada e salva!",160);return true;
    }
    private void Parar(){epoca++;relogio.Stop();tempo.Stop();teclas.Clear();jogador.Visible=true;AtualizarCamera();mundo.Invalidate();mundo.Update();}
    private void Retomar()
    {
        epoca++;teclas.Clear();acumuladoMs=0;
        anteriorMs=ultimoQuadroMs=ultimaAmostraMs=tempo.Elapsed.TotalMilliseconds;
        ReiniciarAmostra();
        tempo.Start();relogio.Start();
    }
    private void Pausar()
    {
        pausado=true;Parar();
        using var tela=new TelaPausa();var escolha=tela.ShowDialog(this);
        if(escolha==DialogResult.Abort){Close();return;}
        if(escolha==DialogResult.Retry){RestaurarCheckpoint();vidas=MaxVidaAtual;}
        AplicarOpcoes();pausado=false;Retomar();
    }
    private void Encerrar(bool venceu)
    {
        fim=true;Parar();AtualizarHUD();SaveManager.Registrar(pontos);
        if(venceu){SaveManager.Dados.Concluido=true;SaveManager.Dados.Campanha=null;SaveManager.Gravar();Historia.Exibir(this,Historia.Final);}
        using Form tela=venceu?new Vitoria(pontos,bits,derrotados):new GameOver(pontos,bits,derrotados,indiceFase+1);
        var escolha=tela.ShowDialog(this);
        if(escolha!=DialogResult.Retry){Close();return;}
        if(venceu){bits=pontos=derrotados=melhoriasVida=melhoriasDash=melhoriasDisparo=0;IniciarFase(0);Historia.Exibir(this,Historia.Intro);Historia.Exibir(this,Historia.Reino(0));}
        else {RestaurarCheckpoint();vidas=MaxVidaAtual;}
        AudioManager.Musica(Historia.Temas[indiceFase]);fim=false;Retomar();
    }
}
