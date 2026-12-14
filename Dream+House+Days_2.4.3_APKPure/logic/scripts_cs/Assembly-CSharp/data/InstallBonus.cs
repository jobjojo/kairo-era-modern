using java.io;
using kairo.unity.ui;
using kairo.unity.util;
using main;

namespace data;

public class InstallBonus : BaseData
{
	public static AppData apdat_;

	public int getNum_;

	public int gid_;

	public bool free_;

	public string name_ja_;

	public string package_ja_;

	public string name_en_;

	public string package_en_;

	public SecureLong getTime_;

	public bool new_;

	public bool newDelete_;

	public bool isInstall_;

	public Image icon_;

	public InstallBonus()
	{
	}

	public InstallBonus(string[] src, int index)
	{
	}

	public void Load(string[] src, int index)
	{
	}

	public bool IsCurrentLanguageApp()
	{
		return false;
	}

	public string GetAppID()
	{
		return null;
	}

	public string GetAppName()
	{
		return null;
	}

	public void Deserialize(InputStream stream)
	{
	}

	public void Serialize(OutputStream os)
	{
	}

	public bool IsGet()
	{
		return false;
	}

	public bool IsAddBonus()
	{
		return false;
	}

	public void NewGame()
	{
	}

	public void LoadIcon(JarInflater jar)
	{
	}
}
