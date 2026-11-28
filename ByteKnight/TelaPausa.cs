namespace ByteKnight;

public sealed class TelaPausa : Form
{
    public TelaPausa()
    {
        AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(400,340);StartPosition=FormStartPosition.CenterParent;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;ShowInTaskbar=false;
        BackColor=Color.FromArgb(20,24,34);Text="ByteKnight | Pausa";
        var titulo=new Label{Text="PAUSADO",ForeColor=Color.Gold,Font=new Font("Impact",32),TextAlign=ContentAlignment.MiddleCenter};titulo.SetBounds(10,10,380,65);Controls.Add(titulo);
        var continuar=Criar("CONTINUAR",85,DialogResult.OK);AcceptButton=continuar;CancelButton=continuar;
        Criar("REINICIAR DO CHECKPOINT",145,DialogResult.Retry);var cfg=Criar("CONFIGURAÇÕES",205,DialogResult.None);cfg.Click+=(s,e)=>{using var t=new TelaConfiguracoes();t.ShowDialog(this);};Criar("MENU PRINCIPAL",265,DialogResult.Abort);
    }
    private Button Criar(string texto,int y,DialogResult r)
    {
        var b=new Button{Text=texto,DialogResult=r,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(51,65,81),ForeColor=Color.White,Font=new Font("Segoe UI",11,FontStyle.Bold),Cursor=Cursors.Hand};b.FlatAppearance.BorderSize=0;b.SetBounds(50,y,300,43);Controls.Add(b);return b;
    }
}
