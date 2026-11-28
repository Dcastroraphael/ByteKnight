namespace ByteKnight;

internal sealed class FragmentoCarmesim : JanelaMenu
{
    public FragmentoCarmesim():base("Fragmento Carmesim",520,330)
    {
        var cristal=Rotulo("◆",10,18,500,80,42,true);
        cristal.ForeColor=Color.FromArgb(220,63,105);
        Rotulo("FRAGMENTO CARMESIM",15,100,490,38,22,true);
        Rotulo("Você encontrou um fragmento que não pertence a esta era.\n\nO Código guarda memórias que nem o tempo consegue apagar.\n\nToda lenda começa com uma linha de código.",25,145,470,114,12);
        var voltar=Botao("VOLTAR",270,Close,90,340);
        AcceptButton=voltar;
        CancelButton=voltar;
    }
}
