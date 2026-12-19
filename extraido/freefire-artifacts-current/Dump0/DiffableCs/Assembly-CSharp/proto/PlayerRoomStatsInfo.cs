// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlayerRoomStatsInfo // TypeDefIndex: 7247
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public List<RoomWinStats> win_stats; // 0x18
	[ProtoMember(3)]
	public List<RoomFriendWinStats> friend_stats; // 0x20

	// Methods

	// RVA: 0x3A8EC80 Offset: 0x3A8EC80 VA: 0x3A8EC80
	public void .ctor() { }
}
