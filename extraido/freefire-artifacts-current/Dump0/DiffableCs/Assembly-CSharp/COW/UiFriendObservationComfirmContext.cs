// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class UiFriendObservationComfirmContext : IEventContext // TypeDefIndex: 12473
{

	// Fields
	public readonly ulong FriendAccountID; // 0x10
	public readonly uint MatchMode; // 0x18
	public readonly uint GameMode; // 0x1C
	public readonly ulong RoomId; // 0x20
	public readonly bool IsAfterMapDownLoad; // 0x28

	// Methods

	// RVA: 0x5409EBC Offset: 0x5409EBC VA: 0x5409EBC
	public void .ctor() { }

	// RVA: 0x5409EEC Offset: 0x5409EEC VA: 0x5409EEC
	public void .ctor(ulong friendAccountID) { }

	// RVA: 0x5409F20 Offset: 0x5409F20 VA: 0x5409F20
	public void .ctor(ulong friendAccountID, uint matchMode) { }

	// RVA: 0x5409F64 Offset: 0x5409F64 VA: 0x5409F64
	public void .ctor(ulong friendAccountID, uint matchMode, uint gameMode) { }

	// RVA: 0x5409FAC Offset: 0x5409FAC VA: 0x5409FAC
	public void .ctor(ulong friendAccountID, uint matchMode, uint gameMode, ulong roomId) { }

	// RVA: 0x540A000 Offset: 0x540A000 VA: 0x540A000
	public void .ctor(ulong friendAccountID, uint matchMode, uint gameMode, ulong roomId, bool isAfterMapDownLoad) { }
}
