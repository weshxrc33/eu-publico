// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomJoinReq // TypeDefIndex: 2111
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string code; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	public bool is_solo; // 0x28
	[ProtoMember(5)]
	public List<JoinRoomPlayerInfo> players; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string group_name; // 0x38
	[ProtoMember(7)]
	public ulong inviter_account_id; // 0x40
	[ProtoMember(8)]
	public List<AccountIDCPingInfo> ping_list; // 0x48
	[ProtoMember(9, IsPacked = true)]
	public uint[] available_maps; // 0x50
	[ProtoMember(10)]
	public ERoom.Type room_type; // 0x58
	[ProtoMember(11)]
	[DefaultValue("")]
	public string group_abbr_name; // 0x60
	[ProtoMember(12, IsPacked = true)]
	public int[] filters; // 0x68
	[ProtoMember(13)]
	public uint join_type; // 0x70
	[ProtoMember(14)]
	public uint join_scene; // 0x74
	[ProtoMember(15)]
	public uint map_scene; // 0x78
	[ProtoMember(16)]
	[DefaultValue("")]
	public string language; // 0x80
	[ProtoMember(17)]
	public RoomPlatformDetail platform_detail; // 0x88
	[ProtoMember(18)]
	public ulong original_room_id; // 0x90
	[ProtoMember(19)]
	public ulong original_group_id; // 0x98
	[ProtoMember(20)]
	public List<AccountIDCPingInfo> proxy_ping_list; // 0xA0
	[DefaultValue("")]
	[ProtoMember(21)]
	public string room_qr_code; // 0xA8
	[ProtoMember(22)]
	public List<MapVersionInfo> map_versions; // 0xB0
	[ProtoMember(23)]
	[DefaultValue("")]
	public string recruit_code; // 0xB8
	[ProtoMember(24)]
	public uint join_room_channel_type; // 0xC0
	[ProtoMember(25)]
	[DefaultValue("")]
	public string gp_player_id; // 0xC8
	[ProtoMember(26)]
	public long workshop_update_time; // 0xD0

	// Methods

	// RVA: 0x220C3D4 Offset: 0x220C3D4 VA: 0x220C3D4
	public void .ctor() { }
}
