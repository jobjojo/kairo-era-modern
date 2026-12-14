using data;
using java.io;
using kairo.unity.util;
using main;

namespace game;

public class Building
{
	private static AppData apdat_;

	private ChipModel model_;

	private int frame_;

	private int no_;

	public int buildWait_;

	public int buildMaxWait_;

	public int xi_;

	public int yi_;

	public FastVector humans_;

	public int sleepingCount_;

	public bool sleeping_;

	public MapChip[] linkAppears_;

	public int[] linkAppearsDist_;

	public bool updateEntranceReserved_;

	public byte[] combinations_;

	public int fukidashiTime_;

	public int fukidashiTimeMax_;

	public int fukidashiNo_;

	public int addParameterValue_;

	public int addParameterFrame_;

	public const int FUKIDASHI_HEIGHT = 30;

	private int[] deserializeHumans_;

	private static int[] getAroundRect_tmp;

	public Building()
	{
	}

	public Building(int xi, int yi)
	{
	}

	private void Init(int xi, int yi)
	{
	}

	public int GetBuildFrame()
	{
		return 0;
	}

	public bool Update()
	{
		return false;
	}

	public ChipModel GetModel(bool rotate)
	{
		return null;
	}

	public ChipModel GetModel()
	{
		return null;
	}

	public int GetModelId()
	{
		return 0;
	}

	public void SetModelId(int id)
	{
	}

	public void SetModelId(int id, int frame)
	{
	}

	public int GetFrame()
	{
		return 0;
	}

	public void SetFrame(int frame)
	{
	}

	public void BuildEnd()
	{
	}

	public void BuildEnd(bool skip)
	{
	}

	public void DestructEnd()
	{
	}

	public void DestructWallDecoEnd()
	{
	}

	public void DestructMatEnd()
	{
	}

	public int GetUpkeep()
	{
		return 0;
	}

	public int GetDestructCost()
	{
		return 0;
	}

	public bool Check(uint flag)
	{
		return false;
	}

	public bool IsConstructing()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void DeserializeFinal()
	{
	}

	public int[] GetCenter()
	{
		return null;
	}

	public int[] GetCenter(int ofsX, int ofsY)
	{
		return null;
	}

	public bool CheckEnable()
	{
		return false;
	}

	private int[] GetAroundRect()
	{
		return null;
	}

	private int[] GetAroundRect(int range)
	{
		return null;
	}

	public static int[] GetAroundRect(ChipModel model, int x, int y, int range)
	{
		return null;
	}

	public MapChip SearchMapChip(int modelId)
	{
		return null;
	}

	public void SetFukidashi(int id, int time)
	{
	}

	public void UpdateEntrancies()
	{
	}

	public int GetHeight()
	{
		return 0;
	}

	public int GetTotalEarnings()
	{
		return 0;
	}

	public int GetBrain()
	{
		return 0;
	}

	public int GetBrain(bool bonus)
	{
		return 0;
	}

	public int GetBonusBrain()
	{
		return 0;
	}

	public int GetTaste()
	{
		return 0;
	}

	public int GetTaste(bool bonus)
	{
		return 0;
	}

	public int GetBonusTaste()
	{
		return 0;
	}

	public int GetMotion()
	{
		return 0;
	}

	public int GetMotion(bool bonus)
	{
		return 0;
	}

	public int GetBonusMotion()
	{
		return 0;
	}

	public int GetPopular()
	{
		return 0;
	}

	public int GetPopular(bool bonus)
	{
		return 0;
	}

	public int GetBonusPopular()
	{
		return 0;
	}

	public long GetRent()
	{
		return 0L;
	}

	public int GetRent(bool bonus)
	{
		return 0;
	}

	public int GetBonusRent()
	{
		return 0;
	}

	public int GetComfortable()
	{
		return 0;
	}

	public int GetComfortable(bool bonus)
	{
		return 0;
	}

	public int GetBonusComfortable()
	{
		return 0;
	}

	public string GetName()
	{
		return null;
	}
}
