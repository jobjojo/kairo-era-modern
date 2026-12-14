using java.io;
using main;

namespace data;

public class MapGroupData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public string explain_;

	public int star_;

	public int cost_;

	public int ticket_;

	public int frame_;

	public int[][] roomData_;

	public int target_;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int FLAG_INIT = 1;

	public const int ID_NASHI = 0;

	public const int ID_AKICHI = 1;

	public const int ID_IRIGUCHI = 2;

	public const int ID_IRIGUCHI_AKICHI = 3;

	public MapGroupData()
	{
	}

	public MapGroupData(string[] src, int index)
	{
	}

	public void Load(string[] src, int index)
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public bool CheckAvailableData(int mapId)
	{
		return false;
	}

	public void NewGame()
	{
	}
}
