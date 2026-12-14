using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeType("Runtime/Graphics/SpriteFrame.h")]
[ExcludeFromPreset]
[NativeHeader("Runtime/2D/Common/ScriptBindings/SpritesMarshalling.h")]
[NativeHeader("Runtime/2D/Common/SpriteDataAccess.h")]
[NativeHeader("Runtime/Graphics/SpriteUtility.h")]
public sealed class Sprite : Object
{
	[RequiredByNativeCode]
	private Sprite()
	{
	}
}
