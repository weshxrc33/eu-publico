// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class ReturnToLobbyContext : IEventContext // TypeDefIndex: 12312
{

	// Fields
	public readonly float DelaySec; // 0x10
	public readonly string Reason; // 0x18
	public readonly bool HasReason; // 0x20
	public readonly int SpecialReason; // 0x24
	public readonly bool HasSpecialReason; // 0x28
	public readonly bool CanReconnect; // 0x29
	public readonly bool HasCanReconnect; // 0x2A

	// Methods

	// RVA: 0x534F9F0 Offset: 0x534F9F0 VA: 0x534F9F0
	public void .ctor(float delaySec) { }

	// RVA: 0x534FA40 Offset: 0x534FA40 VA: 0x534FA40
	public void .ctor(float delaySec, string reason, int specialReason) { }

	// RVA: 0x534FAA8 Offset: 0x534FAA8 VA: 0x534FAA8
	public void .ctor(float delaySec, string reason, int specialReason, bool canReconnect) { }
}
