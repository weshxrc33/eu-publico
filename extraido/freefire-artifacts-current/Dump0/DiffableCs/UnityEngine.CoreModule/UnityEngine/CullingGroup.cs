// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Camera/CullingGroup.bindings.h")]
public class CullingGroup // TypeDefIndex: 42235
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
	private CullingGroup.StateChanged m_OnStateChanged; // 0x18

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D44FE4 Offset: 0x8D44FE4 VA: 0x8D44FE4
	private static void SendEvents(CullingGroup cullingGroup, IntPtr eventsPtr, int count) { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class StateChanged : MulticastDelegate // TypeDefIndex: 42234
{

	// Methods

	// RVA: 0x8D450BC Offset: 0x8D450BC VA: 0x8D450BC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D45160 Offset: 0x8D45160 VA: 0x8D45160 Slot: 13
	public virtual void Invoke(CullingGroupEvent sphere);
}
