using java.io;
using main;

namespace data;

public class JobData : BaseData
{
	public static AppData apdat_;

	public string name_;

	public int comfortable_;

	public int termBrain_;

	public int termTaste_;

	public int termMotion_;

	public int termPopular_;

	public int termHobby_;

	public int termHobbyExp_;

	public int termSchoolLevel_;

	public int salary_;

	public int maxSalary_;

	public int[] levelUp_;

	public int bedHour_;

	public int wakeupHour_;

	public int head_;

	public int clothHair_;

	public int clothBody_;

	public int clothFoot_;

	public int clothShoe_;

	public int clothAccessory1_;

	public int clothAccessory2_;

	public int talkEnter_;

	public int talkLeave_;

	public int talkFind_;

	public int talkFaile_;

	public int talkSuccess_;

	public int mouth_;

	public int eye_;

	public const int FLAG_INIT = 1;

	public const int FLAG_CHALLENGE_OK = 2;

	public const int FLAG_CHANGE_JOB = 4;

	public const int FLAG_CHANGE_JOB_HIGH_RANK = 8;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public bool new_;

	public const int JOB_FREETER = 0;

	public const int JOB_SYUUKATSU = 1;

	public const int JOB_BABY = 2;

	public const int JOB_YOUZI = 3;

	public const int JOB_CHILD = 4;

	public const int JOB_STUDENT = 5;

	public const int JOB_SYUHU_FEMALE = 6;

	public const int JOB_SYUHU_MALE = 7;

	public const int JOB_JUKENSEI = 8;

	public const int JOB_NENKIN = 9;

	public const int JOB_SARALY_MAN = 10;

	public int outNum_;

	public int level_;

	public JobData()
	{
	}

	public JobData(string src)
	{
	}

	public void Load(string src)
	{
	}

	public void ChangeState(int state)
	{
	}

	public int GetNextLevelUp()
	{
		return 0;
	}

	public int GetLevel()
	{
		return 0;
	}

	public void CountOutNum()
	{
	}

	public int GetSalary()
	{
		return 0;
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
