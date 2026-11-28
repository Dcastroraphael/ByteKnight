namespace ByteKnight;

public class TelaResultado : Form
{
    protected TelaResultado(string titulo,string subtitulo,string estatisticas,string acao,Color cor)
    {
        AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(510,330);StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;
        Text="ByteKnight | "+titulo;BackColor=Color.FromArgb(20,24,34);ForeColor=Color.White;
        var cab=new Label{Text=titulo,Font=new Font("Impact",37),ForeColor=cor,TextAlign=ContentAlignment.MiddleCenter};cab.SetBounds(10,17,490,70);
        var sub=new Label{Text=subtitulo,Font=new Font("Segoe UI",12),TextAlign=ContentAlignment.MiddleCenter};sub.SetBounds(20,92,470,48);
        var stats=new Label{Text=estatisticas,Font=new Font("Segoe UI",12,FontStyle.Bold),ForeColor=Color.Gold,TextAlign=ContentAlignment.MiddleCenter};stats.SetBounds(20,145,470,45);
        Controls.AddRange(new Control[]{cab,sub,stats});
        AcceptButton=Botao(acao,204,DialogResult.Retry,Color.FromArgb(42,114,86));
        CancelButton=Botao("MENU PRINCIPAL",260,DialogResult.Abort,Color.FromArgb(61,64,81));
    }
    private Button Botao(string texto,int y,DialogResult resultado,Color cor)
    {
        var b=new Button{Text=texto,DialogResult=resultado,BackColor=cor,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",11,FontStyle.Bold),Cursor=Cursors.Hand};
        b.FlatAppearance.BorderSize=0;b.SetBounds(100,y,310,43);Controls.Add(b);return b;
    }
}
