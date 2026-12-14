using System.Collections;

namespace System.Security.Policy;

[Serializable]
[MonoTODO]
public sealed class Evidence : IEnumerable, ICollection
{
	private class EvidenceEnumerator : IEnumerator
	{
		private IEnumerator currentEnum;

		private IEnumerator hostEnum;

		private IEnumerator assemblyEnum;

		public object Current => null;

		public EvidenceEnumerator(IEnumerator hostenum, IEnumerator assemblyenum)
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

	private bool _locked;

	private ArrayList hostEvidenceList;

	private ArrayList assemblyEvidenceList;

	private int _hashCode;

	public int Count => 0;

	public bool IsSynchronized => false;

	public object SyncRoot => null;

	internal ArrayList HostEvidenceList => null;

	internal ArrayList AssemblyEvidenceList => null;

	public void CopyTo(Array array, int index)
	{
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
