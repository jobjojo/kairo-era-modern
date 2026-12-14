using System.Collections;

namespace System.Security.Cryptography.X509Certificates;

[Serializable]
public class X509CertificateCollection : CollectionBase
{
	public class X509CertificateEnumerator : IEnumerator
	{
		private IEnumerator enumerator;

		object IEnumerator.Current => null;

		public X509Certificate Current => null;

		public X509CertificateEnumerator(X509CertificateCollection mappings)
		{
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		void IEnumerator.Reset()
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	public X509Certificate get_Item(int index)
	{
		return null;
	}

	public X509CertificateCollection()
	{
	}

	public X509CertificateCollection(X509Certificate[] value)
	{
	}

	public void AddRange(X509Certificate[] value)
	{
	}

	public new X509CertificateEnumerator GetEnumerator()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
