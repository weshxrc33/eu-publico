// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ShadowStateBase // TypeDefIndex: 13740
{

	// Fields
	public uint TargetTickCount; // 0x10
	public uint SimTick; // 0x14
	public float SimStartTime; // 0x18
	public float SimTargetTime; // 0x1C
	public float LastLerpTime; // 0x20

	// Methods

	// RVA: 0x68F63A8 Offset: 0x68F63A8 VA: 0x68F63A8 Slot: 4
	public virtual void Clear() { }

	// RVA: 0x68E8CB0 Offset: 0x68E8CB0 VA: 0x68E8CB0
	public bool IncreaseSimTick() { }

	// RVA: 0x68F6404 Offset: 0x68F6404 VA: 0x68F6404
	public float GetDeltaTimeInLerp() { }

	// RVA: 0x68E8D7C Offset: 0x68E8D7C VA: 0x68E8D7C
	public float GetLerpRatio() { }

	// RVA: 0x68F64E0 Offset: 0x68F64E0 VA: 0x68F64E0
	public float GetRenderLerpRatio() { }

	// RVA: 0x68E9A5C Offset: 0x68E9A5C VA: 0x68E9A5C
	public void .ctor() { }
}
