// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomInviteNtf // TypeDefIndex: 2129
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public RoomPlayerInfo inviter_info; // 0x18
	[ProtoMember(3)]
	public uint map_id; // 0x20
	[ProtoMember(4)]
	public uint game_mode; // 0x24
	[ProtoMember(5)]
	public uint group_mode; // 0x28
	[ProtoMember(6)]
	public ulong owner_id; // 0x30
	[ProtoMember(7)]
	public ERoom.Type room_type; // 0x38
	[ProtoMember(8)]
	public bool auto_accept; // 0x3C
	[DefaultValue("")]
	[ProtoMember(9)]
	public string room_name; // 0x40
	[ProtoMember(10)]
	public uint round_id; // 0x48
	[ProtoMember(11)]
	[DefaultValue("")]
	public string esports_icon; // 0x50
	[ProtoMember(12)]
	public uint stage_id; // 0x58
	[ProtoMember(13)]
	public uint phase_id; // 0x5C

	// Methods

	// RVA: 0x220CB6C Offset: 0x220CB6C VA: 0x220CB6C
	public void .ctor() { }
}
