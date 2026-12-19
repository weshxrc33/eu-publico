// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class StartSoloRoomMatchmakingReq // TypeDefIndex: 2154
{

	// Fields
	[ProtoMember(1)]
	public EMatch.RoomMatchmakingType room_matchmaking_type; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string workshop_code; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] workshop_tag_match_type_ids; // 0x20
	[ProtoMember(4)]
	public bool is_hot_map; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] available_maps; // 0x30
	[ProtoMember(6)]
	public uint matchmaking_scene; // 0x38
	[ProtoMember(7)]
	public bool can_halfway_join; // 0x3C
	[DefaultValue("")]
	[ProtoMember(8)]
	public string language; // 0x40
	[ProtoMember(9)]
	public uint topic_difficulty; // 0x48
	[ProtoMember(10)]
	public List<string> topic_workshop_codes; // 0x50
	[ProtoMember(11)]
	public bool send_gs_prepare_info_to_client; // 0x58
	[ProtoMember(12)]
	public ulong pre_match_id; // 0x60
	[DefaultValue("")]
	[ProtoMember(13)]
	public string pre_workshop_code; // 0x68
	[ProtoMember(14)]
	public uint system_platform; // 0x70
	[ProtoMember(15)]
	public MatchClientInfo client_info; // 0x78
	[ProtoMember(16)]
	public List<WsCodeWithWeight> weight_workshop_codes; // 0x80
	[ProtoMember(17)]
	public RoomPlatformDetail platform_detail; // 0x88
	[ProtoMember(18)]
	[DefaultValue("")]
	public string gp_player_id; // 0x90
	[ProtoMember(19)]
	public bool is_auto_leave_group; // 0x98
	[ProtoMember(20)]
	public bool is_cl_source_newbie_flow; // 0x99
	[ProtoMember(21)]
	public long workshop_update_time; // 0xA0

	// Methods

	// RVA: 0x220D358 Offset: 0x220D358 VA: 0x220D358
	public void .ctor() { }
}
