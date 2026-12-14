using main;

namespace data;

public class ChipType : BaseData
{
	public static AppData apdat_;

	public string name_;

	public string tag_;

	public int[] useCharaDir_;

	public int[] usePos_;

	public int[][] usePosOffset_;

	public int useIconSeb_;

	public int[][] useIconOffset_;

	public int[] actions_;

	public const int TYPE_NONE = 0;

	public const int TYPE_CHAIR = 1;

	public const int TYPE_SOFA = 2;

	public const int TYPE_SENNTAKU_DAI = 6;

	public const int TYPE_PIANO = 8;

	public const int TYPE_SAUNA = 11;

	public const int TYPE_BAR = 15;

	public const int TYPE_HINOKI = 42;

	public const int TYPE_KARAOKE = 45;

	public const int TYPE_IKE = 58;

	public const int TYPE_KANRI_SHITSU = 57;

	public const int TYPE_GOMISUTEBA = 56;

	public const int TYPE_GUITER = 10;

	public const int TYPE_KESYOU_DAI = 12;

	public const int TYPE_BABY_BED = 18;

	public const int TYPE_GAME_KYOUTAI = 22;

	public const int TYPE_GAME = 23;

	public const int TYPE_TV_1X1 = 24;

	public const int TYPE_TV_1X2 = 25;

	public const int TYPE_SHAWA = 28;

	public const int TYPE_BARBEL = 37;

	public const int TYPE_BIKE = 38;

	public const int TYPE_OSHIIRE = 39;

	public const int TYPE_SENMENDAI = 40;

	public const int TYPE_BATH = 41;

	public const int TYPE_TOILET = 49;

	public const int TYPE_SOUZIKI = 52;

	public const int TYPE_BATH_1X1 = 65;

	public const int TYPE_L_CHAIR = 4;

	public const int TYPE_MASSARGE_CHAIR = 64;

	public ChipType()
	{
	}

	public ChipType(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}
}
