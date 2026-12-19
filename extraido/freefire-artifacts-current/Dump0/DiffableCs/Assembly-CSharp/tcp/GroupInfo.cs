// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupInfo : IMessage // TypeDefIndex: 1826
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string region; // 0x18
	[ProtoMember(3)]
	public bool auto_group; // 0x20
	[ProtoMember(4)]
	public uint group_mode; // 0x24
	[ProtoMember(6)]
	public List<GroupMemberInfo> members; // 0x28
	[ProtoMember(7, IsPacked = true)]
	public uint[] map_ids; // 0x30
	[ProtoMember(8)]
	public uint game_mode; // 0x38
	[ProtoMember(9)]
	public uint difficulty; // 0x3C
	[ProtoMember(10)]
	public uint match_mode; // 0x40
	[ProtoMember(11)]
	[DefaultValue("")]
	public string group_code; // 0x48
	[ProtoMember(12)]
	public uint ranking_match_type; // 0x50
	[ProtoMember(13)]
	public bool is_public; // 0x54
	[DefaultValue("")]
	[ProtoMember(14)]
	public string secret_code; // 0x58
	[ProtoMember(15)]
	public uint required_rank; // 0x60
	[DefaultValue("")]
	[ProtoMember(16)]
	public string group_tag; // 0x68
	[ProtoMember(17)]
	public ulong voice_id; // 0x70
	[DefaultValue("")]
	[ProtoMember(18)]
	public string workshop_code; // 0x78
	[DefaultValue("")]
	[ProtoMember(19)]
	public string workshop_name; // 0x80
	[ProtoMember(20)]
	public MaxLobbyDisplayInfo max_lobby_display_info; // 0x88
	[ProtoMember(21)]
	public bool hide_captain_lobby; // 0x90
	[ProtoMember(22)]
	public uint max_required_rank; // 0x94
	[ProtoMember(23)]
	public EMatch.RoomMatchmakingType room_matchmaking_type; // 0x98
	[ProtoMember(24, IsPacked = true)]
	public uint[] workshop_tag_match_type_ids; // 0xA0
	[ProtoMember(25)]
	public EGroup.State state; // 0xA8
	[ProtoMember(26)]
	public bool is_hot_map; // 0xAC
	[ProtoMember(27)]
	public bool need_resource_download; // 0xAD
	[ProtoMember(28)]
	public uint special_mode_event_id; // 0xB0
	[DefaultValue("")]
	[ProtoMember(29)]
	public string group_idc; // 0xB8
	[ProtoMember(30)]
	public List<GroupReservationShowInfo> reservation_shows; // 0xC0
	[DefaultValue("")]
	[ProtoMember(31)]
	public string reservation_code; // 0xC8
	[ProtoMember(32)]
	public bool is_intra_team_battle; // 0xD0
	[ProtoMember(33)]
	[DefaultValue("")]
	public string group_qr_code; // 0xD8
	[ProtoMember(34)]
	public bool enable_honor_challenge; // 0xE0

	// Methods

	// RVA: 0x22047A8 Offset: 0x22047A8 VA: 0x22047A8
	public void .ctor() { }

	// RVA: 0x2204934 Offset: 0x2204934 VA: 0x2204934 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
