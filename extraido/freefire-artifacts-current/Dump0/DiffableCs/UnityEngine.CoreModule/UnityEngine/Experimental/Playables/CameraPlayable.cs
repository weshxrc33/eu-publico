// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Experimental.Playables
[NativeHeader("Runtime/Camera//Director/CameraPlayable.h")]
[RequiredByNativeCode]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Export/Director/CameraPlayable.bindings.h")]
[StaticAccessor("CameraPlayableBindings")]
public struct CameraPlayable : IPlayable, IEquatable<CameraPlayable> // TypeDefIndex: 42833
{

	// Fields
	private PlayableHandle m_Handle; // 0x0

	// Methods

	// RVA: 0x8DCD590 Offset: 0x8DCD590 VA: 0x8DCD590 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8DCD5A8 Offset: 0x8DCD5A8 VA: 0x8DCD5A8 Slot: 5
	public bool Equals(CameraPlayable other) { }
}
