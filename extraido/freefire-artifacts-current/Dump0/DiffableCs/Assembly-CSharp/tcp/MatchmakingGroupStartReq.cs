// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingGroupStartReq // TypeDefIndex: 1976
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] map_ids; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public EMatch.GroupMode group_mode; // 0x20
	[ProtoMember(4)]
	public List<MatchmakingPlayer> players; // 0x28
	[ProtoMember(6)]
	public EMatch.GameMode game_mode; // 0x30
	[ProtoMember(7)]
	public uint difficulty; // 0x34
	[ProtoMember(8)]
	public bool auto_group; // 0x38
	[ProtoMember(9)]
	public List<GroupMemberAccounts> group_members; // 0x40
	[ProtoMember(11)]
	[DefaultValue("")]
	public string group_idc; // 0x48
	[ProtoMember(12)]
	public EMatch.MatchMode match_mode; // 0x50
	[ProtoMember(13)]
	public uint random_map_id; // 0x54
	[ProtoMember(14)]
	public ulong voice_id; // 0x58
	[ProtoMember(15)]
	public List<string> workshop_codes; // 0x60
	[ProtoMember(16)]
	public bool is_workshop_team_contest; // 0x68
	[ProtoMember(17, IsPacked = true)]
	public uint[] workshop_team_counts; // 0x70
	[ProtoMember(18, IsPacked = true)]
	public uint[] valid_map_ids; // 0x78
	[ProtoMember(19)]
	public uint map_priority; // 0x80
	[ProtoMember(20)]
	public uint special_mode_event_id; // 0x84
	[ProtoMember(21)]
	public List<AccountIDCPingInfo> ping_list; // 0x88
	[ProtoMember(22, IsPacked = true)]
	public ulong[] in_social_friends; // 0x90
	[ProtoMember(23)]
	public bool is_intra_team_battle; // 0x98
	[ProtoMember(24)]
	public bool enable_honor_challenge; // 0x99

	// Methods

	// RVA: 0x220A75C Offset: 0x220A75C VA: 0x220A75C
	public void .ctor() { }
}
