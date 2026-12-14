using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[RequiredByNativeCode]
[NativeHeader("Modules/Physics/Collider.h")]
[RequireComponent(typeof(Transform))]
public class Collider : Component
{
}
