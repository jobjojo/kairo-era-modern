using System;
using System.Runtime.InteropServices;

namespace Firebase.Messaging;

internal class FirebaseMessagingInternalPINVOKE
{
	protected class SWIGExceptionHelper
	{
		public delegate void ExceptionDelegate(string message);

		public delegate void ExceptionArgumentDelegate(string message, string paramName);

		private static ExceptionDelegate applicationDelegate;

		private static ExceptionDelegate arithmeticDelegate;

		private static ExceptionDelegate divideByZeroDelegate;

		private static ExceptionDelegate indexOutOfRangeDelegate;

		private static ExceptionDelegate invalidCastDelegate;

		private static ExceptionDelegate invalidOperationDelegate;

		private static ExceptionDelegate ioDelegate;

		private static ExceptionDelegate nullReferenceDelegate;

		private static ExceptionDelegate outOfMemoryDelegate;

		private static ExceptionDelegate overflowDelegate;

		private static ExceptionDelegate systemDelegate;

		private static ExceptionArgumentDelegate argumentDelegate;

		private static ExceptionArgumentDelegate argumentNullDelegate;

		private static ExceptionArgumentDelegate argumentOutOfRangeDelegate;

		[PreserveSig]
		internal static extern void SWIGRegisterExceptionCallbacks_FirebaseMessagingInternal(ExceptionDelegate applicationDelegate, ExceptionDelegate arithmeticDelegate, ExceptionDelegate divideByZeroDelegate, ExceptionDelegate indexOutOfRangeDelegate, ExceptionDelegate invalidCastDelegate, ExceptionDelegate invalidOperationDelegate, ExceptionDelegate ioDelegate, ExceptionDelegate nullReferenceDelegate, ExceptionDelegate outOfMemoryDelegate, ExceptionDelegate overflowDelegate, ExceptionDelegate systemExceptionDelegate);

		[PreserveSig]
		internal static extern void SWIGRegisterExceptionCallbacksArgument_FirebaseMessagingInternal(ExceptionArgumentDelegate argumentDelegate, ExceptionArgumentDelegate argumentNullDelegate, ExceptionArgumentDelegate argumentOutOfRangeDelegate);

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingApplicationException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingArithmeticException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingDivideByZeroException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingIndexOutOfRangeException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingInvalidCastException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingInvalidOperationException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingIOException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingNullReferenceException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingOutOfMemoryException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingOverflowException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionDelegate))]
		private static void SetPendingSystemException(string message)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		private static void SetPendingArgumentException(string message, string paramName)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		private static void SetPendingArgumentNullException(string message, string paramName)
		{
		}

		[MonoPInvokeCallback(typeof(ExceptionArgumentDelegate))]
		private static void SetPendingArgumentOutOfRangeException(string message, string paramName)
		{
		}

		static SWIGExceptionHelper()
		{
		}
	}

	public class SWIGPendingException
	{
		[ThreadStatic]
		private static Exception pendingException;

		private static int numExceptionsPending;

		private static object exceptionsLock;

		public static void Set(Exception e)
		{
		}

		public static Exception Retrieve()
		{
			return null;
		}

		static SWIGPendingException()
		{
		}
	}

	protected class SWIGStringHelper
	{
		public delegate string SWIGStringDelegate(string message);

		private static SWIGStringDelegate stringDelegate;

		[PreserveSig]
		internal static extern void SWIGRegisterStringCallback_FirebaseMessagingInternal(SWIGStringDelegate stringDelegate);

		[MonoPInvokeCallback(typeof(SWIGStringDelegate))]
		private static string CreateString(string cString)
		{
			return null;
		}

		static SWIGStringHelper()
		{
		}
	}

	protected static SWIGExceptionHelper swigExceptionHelper;

	protected static SWIGStringHelper swigStringHelper;

	static FirebaseMessagingInternalPINVOKE()
	{
	}

	[PreserveSig]
	public static extern string AndroidNotificationParamsInternal_channel_id_get(HandleRef jarg1);

	[PreserveSig]
	internal static extern void delete_AndroidNotificationParamsInternal(HandleRef jarg1);

	[PreserveSig]
	internal static extern void delete_FirebaseNotificationInternal(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_title_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_body_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_icon_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_sound_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_badge_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_tag_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_color_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_click_action_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_body_loc_key_get(HandleRef jarg1);

	[PreserveSig]
	public static extern IntPtr FirebaseNotificationInternal_body_loc_args_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseNotificationInternal_title_loc_key_get(HandleRef jarg1);

	[PreserveSig]
	public static extern IntPtr FirebaseNotificationInternal_title_loc_args_get(HandleRef jarg1);

	[PreserveSig]
	public static extern IntPtr FirebaseNotificationInternal_android_get(HandleRef jarg1);

	[PreserveSig]
	internal static extern void delete_FirebaseMessageInternal(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_from_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_to_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_collapse_key_get(HandleRef jarg1);

	[PreserveSig]
	public static extern IntPtr FirebaseMessageInternal_data_get(HandleRef jarg1);

	[PreserveSig]
	public static extern IntPtr FirebaseMessageInternal_raw_data_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_message_id_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_message_type_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_priority_get(HandleRef jarg1);

	[PreserveSig]
	public static extern int FirebaseMessageInternal_time_to_live_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_error_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_error_description_get(HandleRef jarg1);

	[PreserveSig]
	public static extern IntPtr FirebaseMessageInternal_notification_get(HandleRef jarg1);

	[PreserveSig]
	public static extern bool FirebaseMessageInternal_notification_opened_get(HandleRef jarg1);

	[PreserveSig]
	public static extern string FirebaseMessageInternal_link_get(HandleRef jarg1);

	[PreserveSig]
	public static extern void SetTokenRegistrationOnInitEnabled(bool jarg1);

	[PreserveSig]
	public static extern void SetListenerCallbacks(FirebaseMessagingInternal.Listener.MessageReceivedDelegate jarg1, FirebaseMessagingInternal.Listener.TokenReceivedDelegate jarg2);

	[PreserveSig]
	public static extern void SetListenerCallbacksEnabled(bool jarg1, bool jarg2);

	[PreserveSig]
	public static extern void SendPendingEvents();
}
