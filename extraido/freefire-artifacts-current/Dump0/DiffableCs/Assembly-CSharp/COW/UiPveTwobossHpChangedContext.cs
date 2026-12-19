// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiPveTwobossHpChangedContext : IEventContext // TypeDefIndex: 12683
{

	// Fields
	public readonly uint NewHp; // 0x10
	public readonly uint MaxHp; // 0x14
	public readonly ulong NewBossID; // 0x18
	public readonly string Name; // 0x20

	// Methods

	// RVA: 0x54F9924 Offset: 0x54F9924 VA: 0x54F9924
	public void .ctor() { }

	// RVA: 0x54F9958 Offset: 0x54F9958 VA: 0x54F9958
	public void .ctor(uint newHp) { }

	// RVA: 0x54F9998 Offset: 0x54F9998 VA: 0x54F9998
	public void .ctor(uint newHp, uint maxHp) { }

	// RVA: 0x54F99E0 Offset: 0x54F99E0 VA: 0x54F99E0
	public void .ctor(uint newHp, uint maxHp, ulong newBossID) { }

	// RVA: 0x54F9A2C Offset: 0x54F9A2C VA: 0x54F9A2C
	public void .ctor(uint newHp, uint maxHp, ulong newBossID, string name) { }
}
