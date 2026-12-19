// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomLeaveNtf // TypeDefIndex: 2118
{

	// Fields
	[ProtoMember(2)]
	public RoomInfo room_info; // 0x10
	[ProtoMember(3)]
	public List<RoomPlayerInfo> leave_players; // 0x18

	// Methods

	// RVA: 0x220C92C Offset: 0x220C92C VA: 0x220C92C
	public void .ctor() { }
}
