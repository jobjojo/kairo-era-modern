using form;
using java.io;
using java.util;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace friend;

public class FriendData
{
	public class Friend
	{
		public string friendId_;

		public string name_;

		public int state_;

		public int minute_;

		public const int STATE_APPLY = 1;

		public const int STATE_APPLY_WAIT = 2;

		public const int STATE_FRIEND = 3;

		public Friend()
		{
		}

		public Friend(string friendId, string name, int state, int minute)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	private class FriendPlayTimeData
	{
		public string friendId_;

		public int minute_;

		public int state_;

		public FriendPlayTimeData()
		{
		}

		public FriendPlayTimeData(string friendId, int minute, int state)
		{
		}

		public void Serialize(OutputStream os)
		{
		}

		public void Deserialize(InputStream stream)
		{
		}
	}

	internal static FriendData instance_;

	internal static AppData apdat_;

	internal static string errorUrl_;

	internal static int errorCode_;

	internal static string errorText_;

	public const int RESFRIEND_SEB_TRIAL = 0;

	public const int RESFRIEND_SEB_STUDENT = 1;

	public const int RESFRIEND_SEB_OBJ01 = 2;

	public ResourceManager resFriend_;

	public const int ERROR_FRIEND_FULL = -10;

	public const int ERROR_APPLY_FULL = -11;

	public const int ERROR_ALREADY_APPLY = -12;

	public const int ERROR_ALREADY_FRIEND = -13;

	public const int ERROR_SEARCH_NOT_FOUND = -14;

	public const int ERROR_FAILE_APPROBE = -15;

	public const int ERROR_CONNECTION = -99;

	public static string ERROR_MSG_FRIEND_FULL;

	public static string ERROR_SUB_MSG_FRIEND_FULL;

	public static string ERROR_MSG_APPLY_FULL;

	public static string ERROR_SUB_MSG_APPLY_FULL;

	public static string ERROR_MSG_ALREADY_APPLY;

	public static string ERROR_SUB_MSG_ALREADY_APPLY;

	public static string ERROR_MSG_ALREADY_FRIEND;

	public static string ERROR_SUB_MSG_ALREADY_FRIEND;

	public static string ERROR_MSG_FAILE_APPROBE;

	public static string ERROR_SUB_MSG_FAILE_APPROBE;

	public static string ERROR_MSG_SEARCH_NOT_FOUND;

	public static string ERROR_SUB_MSG_SEARCH_NOT_FOUND;

	public static string ERROR_MSG_CONNECTION;

	public static string ERROR_SUB_CONNECTION;

	public static string INTRODUCTION_APPLY_SUBJECT;

	public static string INTRODUCTION_APPLY_TEXT;

	public static string INTRODUCTION_SUBJECT;

	public static string INTRODUCTION_TEXT;

	public Property friSave_;

	public const int FRISAVEP_END = 0;

	public static readonly Property[] defFriSaveP_;

	public const int FRISAVEI_FLAG = 0;

	public const int FRISAVEI_MINUTE_MY = 1;

	public const int FRISAVEI_MINUTE_PREVIOUS = 2;

	public const int FRISAVEI_MINUTE_DIFF = 3;

	public const int FRISAVEI_MINUTE_TOTAL = 4;

	public const int FRISAVEI_SAVE_VERSION = 5;

	public const int FRISAVEI_NEW_FRIEND_BONUS_COUNT = 6;

	public const int FRISAVEI_END = 7;

	public static readonly int[] defFriSaveI_;

	public const int FRISAVE_FLAG_ABOUT_FRIEND = 1;

	public const int FRISAVEL_END = 0;

	public static readonly long[] defFriSaveL_;

	public const int FRISAVES_FRIEND_ID = 0;

	public const int FRISAVES_FRIEND_NAME = 1;

	public const int FRISAVES_END = 1;

	public static readonly string[] defFriSaveS_;

	public const int FRISAVEB_FRIEND_HISTORY = 0;

	public const int FRISAVEB_NEW_FRIEND = 1;

	public const int FRISAVEB_END = 2;

	public static readonly byte[][] defFriSaveB_;

	public const int PLAY_BONUS_INTERVAL_MINUTE = 40;

	public const int PLAY_BONUS_MAX = 5;

	public const int PLAY_NEW_FRIEND_BONUS = 5;

	public const int PLAY_NEW_FRIEND_BONUS_LIMIT = 5;

	public Vector friendList_;

	public Vector applyList_;

	public Vector newFriendList_;

	private Friend randomFriend_;

	private bool friendDataUpdated_;

	public bool alreadyCheckPlayTimeBonus_;

	public bool alreadyCheckNewFriendBonus_;

	public int previousUpdateMinute_;

	private Vector friendHistory_;

	private FriendData()
	{
	}

	public static FriendData GetInstance()
	{
		return null;
	}

	public void InitFriendSaveData()
	{
	}

	public bool LoadFriendData()
	{
		return false;
	}

	public void SaveFriendData()
	{
	}

	public void SerializeFriendBinalyData()
	{
	}

	public void DeserializeFriendBinalyData()
	{
	}

	public static int GetErrorCode()
	{
		return 0;
	}

	public static string GetErrorText()
	{
		return null;
	}

	public static string GetErrorUrl()
	{
		return null;
	}

	public bool AlreadyGetFriendId()
	{
		return false;
	}

	public string CgiRegistFriendData(string name)
	{
		return null;
	}

	public string CgiRegistFriendData(int minute)
	{
		return null;
	}

	public string CgiRegistFriendData(string name, int minute)
	{
		return null;
	}

	public Vector CgiGetFriendList()
	{
		return null;
	}

	public Friend CgiSearchFriend(string friendId)
	{
		return null;
	}

	public int CgiApplyFriend(string friendId)
	{
		return 0;
	}

	public int CgiApproveFriend(string friendId)
	{
		return 0;
	}

	public int CgiRefuseFriend(string friendId)
	{
		return 0;
	}

	public Friend CgiRandomFriend()
	{
		return null;
	}

	public string GetFriendName()
	{
		return null;
	}

	public string GetFriendID()
	{
		return null;
	}

	public string GetFriendID(bool checkid)
	{
		return null;
	}

	public void SetFriendId(string friendid)
	{
	}

	public void SetFriendName(string name)
	{
	}

	public int GetPlayBonus()
	{
		return 0;
	}

	public FriendForm GetCurrentForm()
	{
		return null;
	}

	public FriendForm GetCurrentForm(Friend friend)
	{
		return null;
	}

	public void RefreshFriendList()
	{
	}

	public bool UpdateRandomFriend()
	{
		return false;
	}

	public bool ExistRandomFriend()
	{
		return false;
	}

	public Friend GetRandomFriend()
	{
		return null;
	}

	public int[] DrawRandomFriend(Graphics g)
	{
		return null;
	}

	public static string[] GetErrorMsg()
	{
		return null;
	}

	public static string[] GetErrorMsg(string param)
	{
		return null;
	}

	public static void ActionSendMail(string subject, string text)
	{
	}

	public bool IsFriendDataUpdated()
	{
		return false;
	}

	public void InitializeData()
	{
	}

	public void PrintFriendData()
	{
	}

	public static bool IsEffectiveRegistName(string name)
	{
		return false;
	}

	public static bool IsEffectiveRegistName(string name, int max)
	{
		return false;
	}

	public int GetNewFriendBonusNum()
	{
		return 0;
	}
}
