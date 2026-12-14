namespace data;

public class ActionItem : BaseData
{
	public string name_;

	public int icon_;

	public const int ID_ITEM = 0;

	public const int ID_BUILD = 1;

	public const int ID_LOT = 2;

	public const int ID_END = 3;

	public const int ID_NOTHING = 0;

	public const int ID_OUT = 1;

	public const int ID_KYOROKYORO = 2;

	public const int ID_TABERU = 22;

	public const int FLAG_INIT = 1;

	public ActionItem()
	{
	}

	public ActionItem(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void NewGame()
	{
	}
}
