namespace ByteKnight;

public partial class Form1 : Form
{
    private Button continuar=null!, opcoes=null!,creditos=null!;
    private Label recorde=null!;
    private int toquesFragmento;
    public Form1(){InitializeComponent();}
    private void Form1_Load(object sender,EventArgs e)
    {
        WindowState=FormWindowState.Normal;AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(960,540);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;DoubleBuffered=true;
        BackgroundImage=Assets.Get("backgrounds/reino4.png");BackgroundImageLayout=ImageLayout.Stretch;Text="ByteKnight | A Lenda do Código";
        lblTitulo.Font=new Font("Impact",54);lblTitulo.ForeColor=Color.Wheat;lblTitulo.Text="BYTEKNIGHT";lblTitulo.Location=new Point(55,42);
        lblSubtitulo.Font=new Font("Segoe UI",18,FontStyle.Italic);lblSubtitulo.ForeColor=Color.WhiteSmoke;lblSubtitulo.Location=new Point(63,135);
        recorde=new Label{BackColor=Color.FromArgb(23,26,37),ForeColor=Color.Wheat,Font=new Font("Segoe UI",12,FontStyle.Bold),TextAlign=ContentAlignment.MiddleLeft};recorde.SetBounds(64,193,450,68);Controls.Add(recorde);
        Estilo(btnJogar,"NOVA PARTIDA",Color.FromArgb(40,102,82),270);
        continuar=Novo("CONTINUAR",320,()=>AbrirJogo(true));opcoes=Novo("CONFIGURAÇÕES",370,()=>{using var f=new TelaConfiguracoes();f.ShowDialog(this);});creditos=Novo("CRÉDITOS",420,()=>{using var f=new TelaCreditos();f.ShowDialog(this);});
        Estilo(btnSair,"SAIR",Color.FromArgb(88,49,60),470);
        var fragmento=new Button{Text="◆",Font=new Font("Segoe UI Symbol",15,FontStyle.Bold),ForeColor=Color.FromArgb(204,77,112),BackColor=Color.FromArgb(30,21,36),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,TabStop=false,AccessibleName="Fragmento carmesim"};
        fragmento.FlatAppearance.BorderSize=0;fragmento.SetBounds(902,482,40,40);fragmento.Click+=(s,e)=>AbrirFragmento();Controls.Add(fragmento);
        AtualizarMenu();AudioManager.Musica("menu");
        if(SaveManager.Erro!=null)MessageBox.Show(this,SaveManager.Erro,"ByteKnight",MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    private void Estilo(Button b,string texto,Color cor,int y){b.Text=texto;b.SetBounds(64,y,320,43);b.Font=new Font("Segoe UI",12,FontStyle.Bold);b.ForeColor=Color.White;b.BackColor=cor;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.Cursor=Cursors.Hand;}
    private Button Novo(string texto,int y,Action acao){var b=new Button();Estilo(b,texto,Color.FromArgb(48,60,76),y);b.Click+=(s,e)=>acao();Controls.Add(b);return b;}
    private void AtualizarMenu(){var d=SaveManager.Dados;continuar.Enabled=d.Campanha!=null;recorde.Text=$"  RECORDE: {d.Recorde:00000}\n  REINOS ALCANÇADOS: {d.ReinoMax+1}/5{(d.Concluido?" · CAMPANHA CONCLUÍDA":"")}";}
    private void AbrirJogo(bool retomar)
    {
        if(!retomar&&SaveManager.Dados.Campanha!=null&&MessageBox.Show(this,"Iniciar uma nova partida substitui o checkpoint salvo. Continuar?","Nova partida",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
        using var jogo=new Game(retomar);Hide();try{jogo.ShowDialog();}finally{if(!IsDisposed){Show();Activate();AtualizarMenu();AudioManager.Musica("menu");}}
    }
    private void AbrirFragmento()
    {
        if(++toquesFragmento<3)return;
        toquesFragmento=0;
        AudioManager.Efeito("coin");
        using var segredo=new FragmentoCarmesim();segredo.ShowDialog(this);
    }
    private void btnJogar_Click(object sender,EventArgs e)=>AbrirJogo(false);
    private void btnSair_Click(object sender,EventArgs e)=>Close();
}
