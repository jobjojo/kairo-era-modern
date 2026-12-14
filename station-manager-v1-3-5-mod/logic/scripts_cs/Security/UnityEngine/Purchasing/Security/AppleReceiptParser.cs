using System;
using LipingShare.LCLib.Asn1Processor;

namespace UnityEngine.Purchasing.Security;

public class AppleReceiptParser
{
	public AppleReceipt Parse(byte[] receiptData)
	{
		return null;
	}

	internal AppleReceipt Parse(byte[] receiptData, out PKCS7 receipt)
	{
		receipt = null;
		return null;
	}

	private AppleReceipt ParseReceipt(Asn1Node data)
	{
		return null;
	}

	private AppleInAppPurchaseReceipt ParseInAppReceipt(Asn1Node inApp)
	{
		return null;
	}

	private static DateTime TryParseDateTimeNode(Asn1Node node)
	{
		return default;
	}
}
