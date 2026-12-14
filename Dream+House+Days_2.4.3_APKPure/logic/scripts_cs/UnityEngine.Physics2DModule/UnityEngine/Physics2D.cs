using System.Collections.Generic;
using UnityEngine.Bindings;

namespace UnityEngine;

[NativeHeader("Physics2DScriptingClasses.h")]
[NativeHeader("Physics2DScriptingClasses.h")]
[NativeHeader("Modules/Physics2D/PhysicsManager2D.h")]
[StaticAccessor("GetPhysicsManager2D()", StaticAccessorType.Arrow)]
public class Physics2D
{
	private static List<Rigidbody2D> m_LastDisabledRigidbody2D;
}
