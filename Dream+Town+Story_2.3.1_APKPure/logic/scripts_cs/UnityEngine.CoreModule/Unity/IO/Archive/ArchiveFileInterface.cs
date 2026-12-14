using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.IO.Archive;

[NativeHeader("Runtime/VirtualFileSystem/ArchiveFileSystem/ArchiveFileHandle.h")]
[StaticAccessor("GetManagedArchiveSystem()", StaticAccessorType.Dot)]
[RequiredByNativeCode]
public static class ArchiveFileInterface
{
}
