using UnityEngine.Bindings;

namespace UnityEngine;

[StaticAccessor("GetPhysicsManager()", StaticAccessorType.Dot)]
[NativeHeader("Modules/Physics/PhysicsManager.h")]
public class Physics
{
	private static readonly Collision s_ReusableCollision;
}
