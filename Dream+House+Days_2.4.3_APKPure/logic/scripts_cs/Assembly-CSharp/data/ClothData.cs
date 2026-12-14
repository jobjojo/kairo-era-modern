using java.io;

namespace data;

public class ClothData : BaseData
{
	public string name_;

	public int type_;

	public int[][] data_;

	public int changeCost_;

	public int changeAdd_;

	public int paramType_;

	public int paramInitValue_;

	public int paramAdd_;

	public int leveupCost_;

	public int levelupAdd_;

	public int gender_;

	public const int TYPE_HAIR = 0;

	public const int TYPE_ACCESSORY1 = 1;

	public const int TYPE_ACCESSORY2 = 2;

	public const int TYPE_BODY = 3;

	public const int TYPE_FOOT = 4;

	public const int TYPE_SHOE = 5;

	public const int TYPE_HAND = 6;

	public const int PARAM_TYPE_BRAIN = 0;

	public const int PARAM_TYPE_TASTE = 1;

	public const int PARAM_TYPE_MOTION = 2;

	public const int PARAM_TYPE_POPULAR = 3;

	public static readonly string[] PARAM_TYPE_TEXT;

	public const int FLAG_INIT = 1;

	public const int FLAG_NOT_LIST = 2;

	public const int FLAG_RARE = 4;

	public const int FLAG_SENIOR_ONLY = 8;

	public const int FLAG_CHILD_ONLY = 16;

	public const int FLAG_ALL_OK = 32;

	public const int FLAG_NUDE = 64;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int GENDER_MALE = 0;

	public const int GENDER_FEMALE = 1;

	public const int GENDER_ALL = 2;

	public int level_;

	public ClothData()
	{
	}

	public ClothData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetImgID(int type)
	{
		return 0;
	}

	public int GetLevelupCost()
	{
		return 0;
	}

	public int GetChangeClothCost()
	{
		return 0;
	}

	public void LevelUp()
	{
	}

	public int GetBonusBrain()
	{
		return 0;
	}

	public int GetBonusBrain(int lv)
	{
		return 0;
	}

	public int GetBonusTaste()
	{
		return 0;
	}

	public int GetBonusTaste(int lv)
	{
		return 0;
	}

	public int GetBonusMotion()
	{
		return 0;
	}

	public int GetBonusMotion(int lv)
	{
		return 0;
	}

	public int GetBonusPopular()
	{
		return 0;
	}

	public int GetBonusPopular(int lv)
	{
		return 0;
	}

	public int GetParameter()
	{
		return 0;
	}
}
