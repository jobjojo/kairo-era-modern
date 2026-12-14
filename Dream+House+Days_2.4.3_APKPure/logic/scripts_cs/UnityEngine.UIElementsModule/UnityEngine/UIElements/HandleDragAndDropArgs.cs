using System.Diagnostics;

namespace UnityEngine.UIElements;

internal readonly struct HandleDragAndDropArgs
{
	private readonly DragAndDropArgs m_DragAndDropArgs = default;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private readonly Vector2 position = default;

	internal HandleDragAndDropArgs(Vector2 position, DragAndDropArgs dragAndDropArgs)
	{
	}
}
