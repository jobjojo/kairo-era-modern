using java.io;
using main;

namespace data;

public class ActionTask : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int[] chipTypes_;

	public int item_;

	public int[] next_;

	public int iconSeb_;

	public int iconFrame_;

	public int research_;

	public int researchRange_;

	public int stamina_;

	public int hobbyExp_;

	public int time_;

	public int interval_;

	public int animSeb_;

	public int imgEye_;

	public int imgMouth_;

	public int imgAccessory_;

	public int iconHandSeb_;

	public int iconHandFrame_;

	public int iconHandType_;

	public int useIconSeb_;

	public int useIconFrame_;

	public int num_;

	public const int FLAG_INIT = 1;

	public const int FLAG_FOOD = 2;

	public ActionTask()
	{
	}

	public ActionTask(string src)
	{
	}

	public void Load(string src)
	{
	}

	public ChipType GetChipType(int n)
	{
		return null;
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void CountAction()
	{
	}

	public void NewGame()
	{
	}
}
