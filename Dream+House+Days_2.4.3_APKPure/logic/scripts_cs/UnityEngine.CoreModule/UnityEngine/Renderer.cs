using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Runtime/Graphics/Renderer.h")]
[RequireComponent(typeof(Transform))]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[UsedByNativeCode]
public class Renderer : Component
{
	public int sortingLayerID => 0;

	public int sortingOrder => 0;

	internal int sortingGroupID => 0;

	internal int sortingGroupOrder => 0;
}
