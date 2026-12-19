// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
public class Behaviour : Component // TypeDefIndex: 42422
{

	// Properties
	[NativeProperty]
	[RequiredByNativeCode]
	public bool enabled { get; set; }
	[NativeProperty]
	public bool isActiveAndEnabled { get; }

	// Methods

	// RVA: 0x8D99A0C Offset: 0x8D99A0C VA: 0x8D99A0C
	public bool get_enabled() { }

	// RVA: 0x8D99A5C Offset: 0x8D99A5C VA: 0x8D99A5C
	public void set_enabled(bool value) { }

	[NativeMethod("IsAddedToManager")]
	// RVA: 0x8D99AC0 Offset: 0x8D99AC0 VA: 0x8D99AC0
	public bool get_isActiveAndEnabled() { }

	// RVA: 0x8D99B10 Offset: 0x8D99B10 VA: 0x8D99B10
	public void .ctor() { }
}
