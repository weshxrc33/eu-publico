// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RecruitRoomInfo // TypeDefIndex: 2175
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ERoom.Type room_type; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x1C
	[ProtoMember(4)]
	public uint group_mode; // 0x20
	[ProtoMember(5)]
	public uint map_id; // 0x24
	[ProtoMember(6)]
	public uint cur_member_num; // 0x28
	[ProtoMember(7)]
	public uint max_member_num; // 0x2C
	[ProtoMember(8)]
	[DefaultValue("")]
	public string recruit_code; // 0x30
	[ProtoMember(9)]
	public bool send_world; // 0x38
	[ProtoMember(10)]
	public bool send_guild; // 0x39
	[DefaultValue("")]
	[ProtoMember(11)]
	public string owner_nickname; // 0x40

	// Methods

	// RVA: 0x220D980 Offset: 0x220D980 VA: 0x220D980
	public void .ctor() { }
}
