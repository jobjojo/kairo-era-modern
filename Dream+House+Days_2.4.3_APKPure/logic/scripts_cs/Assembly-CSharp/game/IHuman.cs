using data;
using java.io;
using java.util;
using kairo.unity.ui;
using main;

namespace game;

public class IHuman
{
	private static AppData apdat_;

	public int id_;

	public int characterIndex_;

	public int type_;

	public const int TYPE_RESIDENT = 0;

	public const int TYPE_INSPECTION = 1;

	public const int TYPE_LOVER = 2;

	public const int TYPE_PET = 3;

	public const int TYPE_PARENT = 4;

	public int state_;

	public int money_;

	public int brain_;

	public int taste_;

	public int motion_;

	public int popular_;

	public int hand_;

	public int hair_;

	public int head_;

	public int body_;

	public int foot_;

	public int mouth_;

	public int eye_;

	public int shoe_;

	public int accessory1_;

	public int accessory2_;

	public int clothHair_;

	public int clothBody_;

	public int clothFoot_;

	public int clothShoe_;

	public int clothAccessory1_;

	public int clothAccessory2_;

	public int physique_;

	public int height_;

	public int gender_;

	public string lastName_;

	public string firstName_;

	public int age_;

	public int generation_;

	public int personality_;

	public int[] haveTitles_;

	public IHuman[] lovers_;

	public int skinship_;

	public const int LOVER_UNFINDED = -1;

	public const int LOVER_FINDED = 0;

	public IHuman()
	{
	}

	public IHuman(int type, int charaIndex)
	{
	}

	internal void Init(int type, int charaIndex)
	{
	}

	private void Init()
	{
	}

	private bool CheckSameName(string first_name, string last_name, Vector humans, IHuman exclude)
	{
		return false;
	}

	public virtual void Serialize(OutputStream os)
	{
	}

	public virtual void Deserialize(InputStream stream)
	{
	}

	public void DrawHumanBustUp(Graphics g, int x, int y, int dir, int eye, int mouth)
	{
	}

	public void DrawHumanHead(Graphics g, int x, int y, int dir, int eye, int mouth, bool bUseClip = true)
	{
	}

	public void UpdateCloth(bool initialize)
	{
	}

	public void UpdateFindCloth()
	{
	}

	public Character GetCharacter()
	{
		return null;
	}

	public void SetClothData(int type, int value)
	{
	}

	public ClothData GetClothData(int type)
	{
		return null;
	}

	public string GetFullName()
	{
		return null;
	}

	public string GetFullName(bool honorific)
	{
		return null;
	}

	public string GetLastName()
	{
		return null;
	}

	public string GetLastName(bool honorific)
	{
		return null;
	}

	public string GetFirstName()
	{
		return null;
	}

	public string GetFirstName(bool honorific)
	{
		return null;
	}

	public int GetProposeRatio()
	{
		return 0;
	}

	public int GetTitleCount()
	{
		return 0;
	}

	public int GetTitleCount(bool exclude_marriage)
	{
		return 0;
	}

	public bool HaveTitle(int title)
	{
		return false;
	}

	public void SetGainTitle(int title)
	{
	}

	public void InitTitle()
	{
	}

	public int GetTotalSkinShip()
	{
		return 0;
	}

	public static IHuman CreateParent(IHuman src)
	{
		return null;
	}
}
