namespace ByteKnight;

internal class JanelaMenu : Form
{
    protected static readonly Color Fundo=Color.FromArgb(20,24,34);
    protected JanelaMenu(string titulo,int width,int height)
    {
        Text="ByteKnight | "+titulo;AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(width,height);StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;BackColor=Fundo;ForeColor=Color.WhiteSmoke;
    }
    protected Label Rotulo(string texto,int x,int y,int w,int h,int size=12,bool bold=false)
    {var l=new Label{Text=texto,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),ForeColor=bold?Color.Wheat:Color.WhiteSmoke,TextAlign=ContentAlignment.MiddleCenter};l.SetBounds(x,y,w,h);Controls.Add(l);return l;}
    protected Button Botao(string texto,int y,Action acao,int x=50,int w=340)
    {var b=new Button{Text=texto,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(51,68,82),ForeColor=Color.White,Font=new Font("Segoe UI",11,FontStyle.Bold),Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;b.SetBounds(x,y,w,42);b.Click+=(s,e)=>acao();Controls.Add(b);return b;}
}
internal sealed class TelaConfiguracoes : JanelaMenu
{
    public TelaConfiguracoes():base("Configurações",440,440)
    {
        Rotulo("CONFIGURAÇÕES",10,10,420,48,22,true);var o=SaveManager.Dados.Opcoes;
        Check("Modo leve (30 FPS; desligado = 60 FPS)",65,o.Leve,v=>o.Leve=v);
        Check("Partículas e efeitos extras",105,o.EfeitosVisuais,v=>o.EfeitosVisuais=v);
        Check("Mostrar FPS / UPS",145,o.MostrarFps,v=>o.MostrarFps=v);
        Check("Música de fundo",185,o.Musica,v=>o.Musica=v);
        Check("Efeitos sonoros",225,o.Sons,v=>o.Sons=v);
        Check("Narração gravada (se disponível)",265,o.Narracao,v=>o.Narracao=v);
        Check("Tela cheia durante a partida (F11)",305,o.TelaCheia,v=>o.TelaCheia=v);
        var b=Botao("SALVAR E VOLTAR",375,Close);AcceptButton=b;
        FormClosed+=(s,e)=>{SaveManager.Gravar();AudioManager.Aplicar();};
    }
    private void Check(string texto,int y,bool valor,Action<bool> change)
    {var c=new CheckBox{Text=texto,Checked=valor,ForeColor=Color.WhiteSmoke,Font=new Font("Segoe UI",11),AutoSize=false};c.SetBounds(32,y,380,36);c.CheckedChanged+=(s,e)=>{change(c.Checked);AudioManager.Aplicar();};Controls.Add(c);}
}
internal sealed class TelaCreditos : JanelaMenu
{
    public TelaCreditos():base("Créditos",520,330)
    {
        Rotulo("BYTEKNIGHT",15,10,490,58,32,true);
        Rotulo("A Lenda do Código · versão 2.5.1 Escolar",15,73,490,35,15);
        Rotulo("Projeto de Desenvolvimento de Sistemas\nETEC de Taboão da Serra · 2026\nRaphael de Castro Diniz e Gustavo Liberato Martins\n\nSprites originais do projeto e arte pixel procedural.\nMúsica e efeitos sintetizados para o jogo.",20,112,480,145,11);
        AcceptButton=Botao("VOLTAR",270,Close,90,340);
    }
}
internal sealed class TelaLoja : JanelaMenu
{
    private readonly Label saldo;
    private readonly Button[] botoes=new Button[3];
    private readonly Func<int,bool> comprar;
    private readonly Func<(int bits,int vida,int tiro,int dash)> estado;
    public TelaLoja(Func<int,bool> comprar,Func<(int bits,int vida,int tiro,int dash)> estado):base("Santuário dos BITS",440,320)
    {
        this.comprar=comprar;this.estado=estado;
        Rotulo("SANTUÁRIO DOS BITS",10,10,420,48,21,true);saldo=Rotulo("",20,60,400,30,12,true);
        for(int i=0;i<3;i++){int id=i;botoes[i]=Botao("",96+i*52,()=>{comprar(id);Atualizar();});}
        var voltar=Botao("VOLTAR À JORNADA",262,Close);AcceptButton=voltar;CancelButton=voltar;Atualizar();
    }
    private void Atualizar(){var (bits,vida,tiro,dash)=estado();saldo.Text=$"Saldo: {bits} BITS";int[] n={vida,tiro,dash},cost={6,5,4};string[] nomes={"Vitalidade +1","Disparo mais rápido","Dash mais frequente"};for(int i=0;i<3;i++){botoes[i].Text=n[i]>=2?$"{nomes[i]} · máximo":$"{nomes[i]} ({n[i]}/2) · {cost[i]} BITS";botoes[i].Enabled=n[i]<2&&bits>=cost[i];}}
}
