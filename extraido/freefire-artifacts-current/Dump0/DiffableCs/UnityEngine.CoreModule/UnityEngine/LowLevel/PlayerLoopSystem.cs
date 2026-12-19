// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.LowLevel
[MovedFrom("UnityEngine.Experimental.LowLevel")]
public struct PlayerLoopSystem // TypeDefIndex: 42551
{

	// Fields
	public Type type; // 0x0
	public PlayerLoopSystem[] subSystemList; // 0x8
	public PlayerLoopSystem.UpdateFunction updateDelegate; // 0x10
	public IntPtr updateFunction; // 0x18
	public IntPtr loopConditionFunction; // 0x20

	// Methods

	// RVA: 0x8DB6818 Offset: 0x8DB6818 VA: 0x8DB6818 Slot: 3
	public override string ToString() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class UpdateFunction : MulticastDelegate // TypeDefIndex: 42550
{

	// Methods

	// RVA: 0x8DB68E8 Offset: 0x8DB68E8 VA: 0x8DB68E8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8DB6988 Offset: 0x8DB6988 VA: 0x8DB6988 Slot: 13
	public virtual void Invoke();
}
