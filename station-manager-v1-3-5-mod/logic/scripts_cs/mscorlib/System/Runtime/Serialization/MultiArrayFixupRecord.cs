namespace System.Runtime.Serialization;

internal class MultiArrayFixupRecord : BaseFixupRecord
{
	private int[] _indices;

	public MultiArrayFixupRecord(ObjectRecord objectToBeFixed, int[] indices, ObjectRecord objectRequired)
		: base(null, null)
	{
	}

	protected override void FixupImpl(ObjectManager manager)
	{
	}
}
