// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomJoinNtf // TypeDefIndex: 2117
{

	// Fields
	[ProtoMember(1)]
	public List<RoomPlayerInfo> join_player_list; // 0x10
	[ProtoMember(2)]
	public RoomInfo room_info; // 0x18

	// Methods

	// RVA: 0x220C8A0 Offset: 0x220C8A0 VA: 0x220C8A0
	public void .ctor() { }
}
