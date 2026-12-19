// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class EndMatchmakingContext : IEventContext // TypeDefIndex: 12291
{

	// Fields
	public readonly uint ErrorCode; // 0x10
	public readonly ulong Match_id; // 0x18
	public readonly int Map_id; // 0x20
	public readonly bool Is_spectator; // 0x24
	public readonly bool HasMatch_id; // 0x25
	public readonly bool HasMap_id; // 0x26
	public readonly bool HasIs_spectator; // 0x27

	// Methods

	// RVA: 0x534E54C Offset: 0x534E54C VA: 0x534E54C
	public void .ctor() { }

	// RVA: 0x534E578 Offset: 0x534E578 VA: 0x534E578
	public void .ctor(uint errorCode) { }

	// RVA: 0x534E5A8 Offset: 0x534E5A8 VA: 0x534E5A8
	public void .ctor(uint errorCode, ulong match_id) { }

	// RVA: 0x534E5F0 Offset: 0x534E5F0 VA: 0x534E5F0
	public void .ctor(uint errorCode, ulong match_id, int map_id) { }

	// RVA: 0x534E640 Offset: 0x534E640 VA: 0x534E640
	public void .ctor(uint errorCode, ulong match_id, int map_id, bool is_spectator) { }
}
