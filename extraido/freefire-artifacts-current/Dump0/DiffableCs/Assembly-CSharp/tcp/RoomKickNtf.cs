// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomKickNtf // TypeDefIndex: 2121
{

	// Fields
	[ProtoMember(1)]
	public RoomPlayerInfo kick_player_info; // 0x10
	[ProtoMember(2)]
	public RoomInfo room_info; // 0x18
	[ProtoMember(3)]
	public List<RoomPlayerInfo> kick_player_infos; // 0x20

	// Methods

	// RVA: 0x220C9C8 Offset: 0x220C9C8 VA: 0x220C9C8
	public void .ctor() { }
}
