// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class RescueContext : IEventContext // TypeDefIndex: 12363
{

	// Fields
	public readonly bool IsStart; // 0x10
	public readonly uint PlayerID; // 0x14
	public readonly ulong EndTimeMs; // 0x18
	public readonly uint TargetPlayerID; // 0x20

	// Methods

	// RVA: 0x5405760 Offset: 0x5405760 VA: 0x5405760
	public void .ctor() { }

	// RVA: 0x5405790 Offset: 0x5405790 VA: 0x5405790
	public void .ctor(bool isStart) { }

	// RVA: 0x54057C4 Offset: 0x54057C4 VA: 0x54057C4
	public void .ctor(bool isStart, uint playerID) { }

	// RVA: 0x5405808 Offset: 0x5405808 VA: 0x5405808
	public void .ctor(bool isStart, uint playerID, ulong endTimeMs) { }

	// RVA: 0x5405850 Offset: 0x5405850 VA: 0x5405850
	public void .ctor(bool isStart, uint playerID, ulong endTimeMs, uint targetPlayerID) { }
}
