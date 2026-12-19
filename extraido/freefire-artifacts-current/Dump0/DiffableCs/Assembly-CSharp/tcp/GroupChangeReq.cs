// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupChangeReq // TypeDefIndex: 1821
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public bool auto_group; // 0x18
	[ProtoMember(3)]
	public uint group_mode; // 0x1C
	[ProtoMember(4)]
	public uint game_mode; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] map_ids; // 0x28
	[ProtoMember(7)]
	public uint difficulty; // 0x30
	[ProtoMember(8)]
	public uint match_mode; // 0x34
	[ProtoMember(9)]
	public uint required_rank; // 0x38
	[ProtoMember(10)]
	[DefaultValue("")]
	public string group_tag; // 0x40
	[ProtoMember(11)]
	[DefaultValue("")]
	public string workshop_code; // 0x48
	[DefaultValue("")]
	[ProtoMember(12)]
	public string workshop_name; // 0x50
	[ProtoMember(13)]
	public uint max_required_rank; // 0x58
	[ProtoMember(14)]
	public EMatch.RoomMatchmakingType room_matchmaking_type; // 0x5C
	[ProtoMember(15, IsPacked = true)]
	public uint[] workshop_tag_match_type_ids; // 0x60
	[ProtoMember(16)]
	public bool set_not_ready; // 0x68
	[ProtoMember(17)]
	public bool need_resource_download; // 0x69
	[ProtoMember(18)]
	public uint special_mode_event_id; // 0x6C
	[ProtoMember(19)]
	public bool is_intra_team_battle; // 0x70
	[ProtoMember(20)]
	public bool enable_honor_challenge; // 0x71

	// Methods

	// RVA: 0x2204460 Offset: 0x2204460 VA: 0x2204460
	public void .ctor() { }
}
