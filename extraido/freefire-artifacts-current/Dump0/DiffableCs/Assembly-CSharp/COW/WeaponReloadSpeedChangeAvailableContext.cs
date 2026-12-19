// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class WeaponReloadSpeedChangeAvailableContext : IEventContext // TypeDefIndex: 12766
{

	// Fields
	public readonly bool Available; // 0x10
	public readonly float AccelerateStartTime; // 0x14
	public readonly float AccelerateEndTime; // 0x18
	public readonly bool HasAccelerateStartTime; // 0x1C
	public readonly bool HasAccelerateEndTime; // 0x1D

	// Methods

	// RVA: 0x54FDE94 Offset: 0x54FDE94 VA: 0x54FDE94
	public void .ctor() { }

	// RVA: 0x54FDEC4 Offset: 0x54FDEC4 VA: 0x54FDEC4
	public void .ctor(bool available) { }

	// RVA: 0x54FDEF8 Offset: 0x54FDEF8 VA: 0x54FDEF8
	public void .ctor(bool available, float accelerateStartTime) { }

	// RVA: 0x54FDF40 Offset: 0x54FDF40 VA: 0x54FDF40
	public void .ctor(bool available, float accelerateStartTime, float accelerateEndTime) { }
}
