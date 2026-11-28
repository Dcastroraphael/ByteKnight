using System.Drawing;

namespace ByteKnight;

public enum TipoEnemy { Normal, Rapido, Tank, Atirador, Chefe }
public record SpawnEnemy(TipoEnemy Tipo, int X, int Chao, int Min, int Max);
public record LevelData(string Nome, string Dica, int Largura, Color Cor,
    Rectangle[] Plataformas, Point[] Moedas, SpawnEnemy[] Inimigos, int Checkpoint, int Saida);

public static class LevelManager
{
    private static Rectangle Piso(int x, int largura) => new(x, 430, largura, 50);
    private static Rectangle Plat(int x, int y, int largura) => new(x,y,largura,18);
    private static Point M(int x,int y) => new(x,y);
    private static SpawnEnemy E(TipoEnemy t,int x,int min,int max,int y=430) => new(t,x,y,min,max);
    public static readonly Rectangle[][] Armadilhas = {
        new[]{new Rectangle(755,412,32,18)},
        new[]{new Rectangle(560,410,42,20),new Rectangle(2210,410,42,20)},
        new[]{new Rectangle(820,410,42,20),new Rectangle(1660,410,42,20)},
        new[]{new Rectangle(610,410,35,20),new Rectangle(1190,410,45,20),new Rectangle(2185,410,42,20)},
        new[]{new Rectangle(780,410,40,20)}
    };
    public static readonly LevelData[] Fases =
    {
        new("A Floresta Esquecida", "Aprenda a pular e a atirar. Elimine os inimigos para abrir o portal.", 2400, Color.FromArgb(32,90,65),
            new[]{Piso(0,810),Piso(910,780),Piso(1800,600),Plat(300,335,180),Plat(1120,325,180),Plat(1450,250,160),Plat(1660,205,112),Plat(1930,320,125)},
            new[]{M(360,295),M(710,380),M(1180,285),M(1510,210),M(2100,380),M(1690,165),M(1980,280)},
            new[]{E(TipoEnemy.Normal,560,490,738),E(TipoEnemy.Normal,1300,1050,1510),E(TipoEnemy.Rapido,2100,1850,2260)}, 1050,2300),
        new("As Cavernas de Cristal", "Use as plataformas para atravessar os abismos. Cuidado com os inimigos rápidos.", 2650, Color.FromArgb(30,65,130),
            new[]{Piso(0,650),Piso(790,650),Piso(1570,1080),Plat(250,330,170),Plat(660,365,120),Plat(1110,320,180),Plat(1435,365,145),Plat(1990,310,210),Plat(2180,225,140),Plat(2350,175,110)},
            new[]{M(320,290),M(710,325),M(1180,280),M(1500,325),M(2090,270),M(2460,380),M(2230,185),M(2380,135)},
            new[]{E(TipoEnemy.Rapido,420,350,550),E(TipoEnemy.Normal,1050,840,1320),E(TipoEnemy.Rapido,1850,1630,2150),E(TipoEnemy.Tank,2390,2220,2490)}, 1710,2550),
        new("A Vila Corrompida", "Inimigos resistentes e magos guardam a passagem.", 2850, Color.FromArgb(115,60,45),
            new[]{Piso(0,900),Piso(1010,850),Piso(1990,860),Plat(360,310,200),Plat(715,245,140),Plat(1220,320,220),Plat(1740,340,150),Plat(2240,315,220),Plat(940,190,115),Plat(2460,235,125)},
            new[]{M(420,270),M(760,205),M(1300,280),M(1810,300),M(2320,275),M(2700,380),M(970,150),M(2500,195)},
            new[]{E(TipoEnemy.Tank,690,570,810),E(TipoEnemy.Atirador,1330,1100,1550),E(TipoEnemy.Rapido,1600,1460,1750),E(TipoEnemy.Normal,2180,2050,2370),E(TipoEnemy.Tank,2600,2450,2700)}, 1150,2750),
        new("A Fortaleza Sombria", "Combine pulos e disparos. Os inimigos disparam de volta.", 3100, Color.FromArgb(90,45,100),
            new[]{Piso(0,660),Piso(810,690),Piso(1640,660),Piso(2440,660),Plat(270,325,180),Plat(655,365,160),Plat(1120,300,220),Plat(1495,365,150),Plat(1890,315,210),Plat(2295,365,150),Plat(2700,300,180),Plat(2900,215,120),Plat(2080,240,110)},
            new[]{M(330,285),M(730,325),M(1200,260),M(1560,325),M(1970,275),M(2360,325),M(2770,260),M(2940,175),M(2120,200)},
            new[]{E(TipoEnemy.Rapido,450,350,570),E(TipoEnemy.Tank,1110,890,1320),E(TipoEnemy.Atirador,1400,1320,1410),E(TipoEnemy.Rapido,1900,1700,2130),E(TipoEnemy.Atirador,2670,2510,2810),E(TipoEnemy.Tank,2870,2790,2940)}, 1770,3000),
        new("O Núcleo da Corrupção", "Derrote o guardião do núcleo. Desvie dos projéteis e das investidas.", 2300, Color.FromArgb(120,28,45),
            new[]{Piso(0,840),Piso(950,1350),Plat(350,325,190),Plat(1080,325,180),Plat(1460,310,175),Plat(1950,310,180),Plat(570,250,120),Plat(720,195,100)},
            new[]{M(420,285),M(1150,285),M(1530,270),M(2020,270),M(610,210),M(750,155)},
            new[]{E(TipoEnemy.Tank,630,490,740),E(TipoEnemy.Chefe,1800,1420,2110)}, 1080,2200)
    };
}
