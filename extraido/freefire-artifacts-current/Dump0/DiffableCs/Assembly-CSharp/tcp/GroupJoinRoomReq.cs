// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupJoinRoomReq // TypeDefIndex: 1823
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string code; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	public bool is_solo; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string group_name; // 0x30
	[ProtoMember(6)]
	public EGroup.RoomType room_type; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string group_abbr_name; // 0x40
	[ProtoMember(8, IsPacked = true)]
	public int[] filters; // 0x48
	[ProtoMember(9)]
	public uint join_type; // 0x50
	[ProtoMember(10)]
	public uint join_scene; // 0x54
	[ProtoMember(11)]
	public ulong original_room_id; // 0x58
	[ProtoMember(12)]
	public uint workshop_map_scene; // 0x60
	[ProtoMember(13)]
	public RoomPlatformDetail platform_detail; // 0x68
	[ProtoMember(14)]
	[DefaultValue("")]
	public string room_qr_code; // 0x70
	[ProtoMember(15)]
	[DefaultValue("")]
	public string recruit_code; // 0x78
	[ProtoMember(16)]
	public uint join_room_channel_type; // 0x80
	[ProtoMember(17)]
	public long workshop_update_time; // 0x88

	// Methods

	// RVA: 0x2204698 Offset: 0x2204698 VA: 0x2204698
	public void .ctor() { }
}
