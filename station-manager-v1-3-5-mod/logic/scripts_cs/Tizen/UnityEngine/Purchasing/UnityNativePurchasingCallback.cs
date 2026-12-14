using System.Runtime.InteropServices;

namespace UnityEngine.Purchasing;

internal delegate void UnityNativePurchasingCallback([In] string subject, [In] string payload, [In] string receipt, [In] string transactionId);
