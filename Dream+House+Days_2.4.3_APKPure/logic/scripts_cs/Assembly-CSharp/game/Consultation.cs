using data;
using java.io;
using main;

namespace game;

public class Consultation
{
	private static AppData apdat_;

	public int id_;

	public CharacterEventData charaEvent_;

	public int count_;

	public const int STATE_WAIT = 0;

	public const int STATE_RUN = 1;

	public const int STATE_FINISH = 2;

	public int state_;

	public bool new_;

	public Consultation()
	{
	}

	public Consultation(CharacterEventData data)
	{
	}

	private void Init()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void ProposeSuccess(IHuman human, IHuman human2)
	{
	}

	public void Start(Human human, bool success)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public int GetRatio(IHuman human1, IHuman human2, PresentData present, PlaceData place)
	{
		return 0;
	}

	public int GetRatio(IHuman human, PresentData present)
	{
		return 0;
	}
}
