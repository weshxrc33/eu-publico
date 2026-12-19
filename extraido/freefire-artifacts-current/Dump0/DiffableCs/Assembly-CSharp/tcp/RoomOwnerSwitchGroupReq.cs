// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomOwnerSwitchGroupReq // TypeDefIndex: 2126
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public uint from_group_pos; // 0x18
	[ProtoMember(3)]
	public ulong from_group_id; // 0x20
	[ProtoMember(4)]
	public uint to_group_pos; // 0x28
	[ProtoMember(5)]
	public ulong to_group_id; // 0x30
	[ProtoMember(6)]
	public ERoom.Type room_type; // 0x38

	// Methods

	// RVA: 0x220CB54 Offset: 0x220CB54 VA: 0x220CB54
	public void .ctor() { }
}
