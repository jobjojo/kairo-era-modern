using form;
using java.io;
using java.util;
using kairo.unity.ui;
using main;
using system.billing.ui;

namespace system.billing;

public class MyBilling : BillingManager
{
	internal static IApplication app_;

	internal static FormManager fm_;

	internal static AppData apdat_;

	public Vector<ConsumeInfo> consumeInfoList_;

	public const int ITEM_AD_OFF = 0;

	public const int TICKET_MAX = 2000;

	public const string TICKET_PRODUCT = "ticket";

	public const string AD_OFF_PRODUCT = "ad";

	public const int SHOP_OWNER = 4;

	public const int SHOP_OWNER_WAIRO = 94;

	public const int BILLING_VER3_YEAR = 2014;

	public static readonly int BILLING_VER3_MONTH;

	public static readonly int BILLING_VER3_DATE;

	private string[][] GetBillingTable()
	{
		return null;
	}

	private MyBilling()
	{
	}

	public new static MyBilling GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public override bool ExecuteApplyTask(ApplyTask task)
	{
		return false;
	}

	public override void Provisioning(ApplyTask task)
	{
	}

	private void RestoreOrderId(ConsumeInfo info)
	{
	}

	public byte[] WriteConsumeInfo()
	{
		return null;
	}

	public void LoadConsumeInfo(byte[] data)
	{
	}

	private void SetupConsumeInfoList()
	{
	}

	private static bool ProductCheck(ConsumeInfo info)
	{
		return false;
	}

	private void SortConsumeInfoList()
	{
	}

	public override void Cancel(ApplyTask task)
	{
	}

	public override bool CheckPlayingGame()
	{
		return false;
	}

	public override byte[] Write()
	{
		return null;
	}

	public int GetPurchaseTicekt()
	{
		return 0;
	}

	public int GetConsumeInfoNum()
	{
		return 0;
	}

	public Vector<ConsumeInfo> GetConsumeInfoList()
	{
		return null;
	}

	public int GetPurchaseTicket(int aryId)
	{
		return 0;
	}

	public ConsumeInfo GetConsumeInfo(int aryId)
	{
		return null;
	}

	public int SubPurchaseTicket(int sub)
	{
		return 0;
	}

	public bool IsVer3YuukouKigenAri()
	{
		return false;
	}

	public bool IsVer2BillingItem(long purchase_millsecond)
	{
		return false;
	}

	public void SerializeV3HikitsugiConsumeInfo(ByteArrayOutputStream baos)
	{
	}

	public void DeserializeV3HikitsugiConsumeInfo(byte[] data)
	{
	}

	public bool CheckNotExecuteApplyTask()
	{
		return false;
	}

	public void SetNotExecuteApplyTaskNotice(bool notice)
	{
	}

	public override bool CheckPaymentProduct_NonConsumable(int productType, string productID, string paymentProduct)
	{
		return false;
	}
}
