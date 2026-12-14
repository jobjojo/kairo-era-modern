using java.io;
using main;

namespace data;

public class ItemData : BaseData
{
	public static AppData apdat_;

	public int sort_;

	public string name_;

	public int icon_;

	public int level_;

	public int have_;

	public int haveMax_;

	public int bonusBrain_;

	public int bonusTaste_;

	public int bonusMotion_;

	public int bonusPopular_;

	public int bonusChipBrain_;

	public int bonusChipTaste_;

	public int bonusChipMotion_;

	public int bonusChipPopular_;

	public int bonusRent_;

	public int bonusComfortable_;

	public int[][] itemScript_;

	public int findTiming_;

	public int[] arrivalData_;

	public int[] purchaseData_;

	public int[][] purchaseScript_;

	public float raiseRatio_;

	public int[][] termsScript_;

	public int[][] execsScript_;

	public string caption_;

	public string explain_;

	public const int FLAG_INIT = 1;

	public const int FLAG_ARRIVAL = 2;

	public const int FLAG_AUTO_ARRIVAL = 4;

	public const int FLAG_EXEC = 8;

	public const int FLAG_CHARACTER_USE = 16;

	public const int FLAG_MAPCHIP_USE = 32;

	public const int FLAG_HOYUUSUU_UNVISIBLE = 64;

	public const int FLAG_MUGEN_MARK = 128;

	public const int FLAG_ONCE = 256;

	public const int PURCHASE_TYPE = 0;

	public const int PURCHASE_PRICE = 1;

	public const int PURCHASE_MAX_PRICE = 2;

	public const int PURCHASE_TYPE_MONEY = 0;

	public const int PURCHASE_TYPE_RESEARCH = 1;

	public const int PURCHASE_TYPE_TICKET = 2;

	public const int TRADEEFF_SATISFACTION = -1;

	public const int TRADEEFF_MONEY = -2;

	public const int ARRIVAL_INTERVAL = 0;

	public const int ARRIVAL_NUM = 1;

	public const int ARRIVAL_MAX_NUM = 2;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public int state_;

	public int saleNum_;

	public int buyNum_;

	public int useNum_;

	public int arrivalHour_;

	public int price_;

	public bool new_;

	public ItemData()
	{
	}

	public ItemData(int no, string src)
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

	public int GetPurchaseCost()
	{
		return 0;
	}

	public void ChangeState(int state)
	{
	}

	public int AddSalesNum(int num)
	{
		return 0;
	}

	public int AddHaveNum(int num)
	{
		return 0;
	}

	public int RaisePrice()
	{
		return 0;
	}

	public int GetPurchaseType()
	{
		return 0;
	}

	public bool IsChangeJobItem()
	{
		return false;
	}

	public bool IsChangeHobbyItem()
	{
		return false;
	}

	public bool IsBuyTicketItem()
	{
		return false;
	}

	public bool IsHikitsugiItem()
	{
		return false;
	}

	public bool IsRenaiItem()
	{
		return false;
	}

	public bool IsLevelUpItem()
	{
		return false;
	}

	public bool IsWakagaeriItem()
	{
		return false;
	}

	public bool IsSenmonbeyaItem()
	{
		return false;
	}

	public bool IsResearchPointItem()
	{
		return false;
	}

	public bool IsResearchSpeedUpItem()
	{
		return false;
	}

	public bool IsCMOff()
	{
		return false;
	}

	public bool IsHighSpeedItem()
	{
		return false;
	}

	public int GetResearchPointItemNum()
	{
		return 0;
	}

	public int GetBuyTicketItemNum()
	{
		return 0;
	}
}
