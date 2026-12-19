// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameServerRoomMatchStatsReq // TypeDefIndex: 7361
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ERoom.Type room_type; // 0x18
	[ProtoMember(3)]
	public List<RoomGroupMatchStats> groups; // 0x20

	// Methods

	// RVA: 0x3A915D4 Offset: 0x3A915D4 VA: 0x3A915D4
	public void .ctor() { }
}
