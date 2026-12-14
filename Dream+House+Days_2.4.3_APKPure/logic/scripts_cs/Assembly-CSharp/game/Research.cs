using data;
using java.io;
using main;

namespace game;

public class Research
{
	private static AppData apdat_;

	public ResearchData data_;

	public int count_;

	public int refIndex_;

	public const int STATE_WAIT = 0;

	public const int STATE_RUN = 1;

	public const int STATE_FINISH = 2;

	public int state_;

	public Research()
	{
	}

	public Research(ResearchData data)
	{
	}

	public Research(ResearchData data, int var_ref)
	{
	}

	private void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void Start()
	{
	}

	public bool ProgressHour(int hour)
	{
		return false;
	}

	public int GetProgress(int hour)
	{
		return 0;
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}
}
