// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupStartRoomMatchmakingReq // TypeDefIndex: 1844
{

	// Fields
	[ProtoMember(1)]
	public EMatch.RoomMatchmakingType room_matchmaking_type; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string workshop_code; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] workshop_tag_match_type_ids; // 0x28
	[ProtoMember(5)]
	public bool is_hot_map; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string workshop_name; // 0x38
	[ProtoMember(7)]
	public uint matchmaking_scene; // 0x40
	[ProtoMember(8)]
	public bool can_halfway_join; // 0x44
	[ProtoMember(9)]
	public uint topic_difficulty; // 0x48
	[ProtoMember(10)]
	public List<string> topic_workshop_codes; // 0x50
	[ProtoMember(11)]
	public bool send_gs_prepare_info_to_client; // 0x58
	[ProtoMember(12)]
	public uint system_platform; // 0x5C
	[ProtoMember(13)]
	public MatchClientInfo client_info; // 0x60
	[ProtoMember(14)]
	public List<WsCodeWithWeight> weight_workshop_codes; // 0x68
	[ProtoMember(15)]
	public RoomPlatformDetail platform_detail; // 0x70
	[ProtoMember(16)]
	public bool is_cl_source_newbie_flow; // 0x78
	[ProtoMember(17)]
	public long workshop_update_time; // 0x80

	// Methods

	// RVA: 0x220885C Offset: 0x220885C VA: 0x220885C
	public void .ctor() { }
}
