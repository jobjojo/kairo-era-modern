using java.io;
using main;

namespace data;

public class CharacterEventData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int type_;

	public int title_;

	public int cost_;

	public string preComment_;

	public string[] comment_;

	public int[] present_;

	public int sebBack_;

	public int talkFind_;

	public int talkChallenge_;

	public int talkFaile_;

	public int talkSuccess_;

	public const int TYPE_PROPOSE = 0;

	public const int TYPE_TITLE = 1;

	public static readonly string[] TYPE_NAME;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public const int FLAG_INIT = 1;

	public CharacterEventData()
	{
	}

	public CharacterEventData(string src)
	{
	}

	public void Load(string src)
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

	public void NewGame()
	{
	}
}
