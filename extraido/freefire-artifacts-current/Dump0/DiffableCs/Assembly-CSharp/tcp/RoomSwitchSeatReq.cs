// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomSwitchSeatReq // TypeDefIndex: 2125
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public ERoom.PlayerRole to_role; // 0x20
	[ProtoMember(4)]
	public uint to_room_pos; // 0x24
	[ProtoMember(5)]
	public uint to_group_pos; // 0x28
	[ProtoMember(6)]
	public ERoom.Type room_type; // 0x2C

	// Methods

	// RVA: 0x220CB4C Offset: 0x220CB4C VA: 0x220CB4C
	public void .ctor() { }
}
