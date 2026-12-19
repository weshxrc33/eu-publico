// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChallengeDesc : IMessage // TypeDefIndex: 10386
{

	// Fields
	[ProtoMember(1)]
	public uint ep_event_id; // 0x10
	[ProtoMember(2)]
	public uint challenge_id; // 0x14
	[ProtoMember(3)]
	public uint challenge_type; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string challenge_desc; // 0x20
	[ProtoMember(5)]
	public uint if_reset; // 0x28
	[ProtoMember(6)]
	public EInventory.AwardType award_type; // 0x2C
	[ProtoMember(7)]
	public uint award_id; // 0x30
	[ProtoMember(8)]
	public uint award_num; // 0x34
	[ProtoMember(9)]
	public uint count_type; // 0x38
	[ProtoMember(11, IsPacked = true)]
	public uint[] role_condition; // 0x40
	[ProtoMember(12)]
	public uint player_count; // 0x48
	[ProtoMember(13)]
	public List<ChallengeCondition> conditions; // 0x50
	[ProtoMember(15)]
	public uint date; // 0x58
	[ProtoMember(16)]
	public uint special_challenge; // 0x5C
	[ProtoMember(17)]
	[DefaultValue("")]
	public string start_time; // 0x60
	[ProtoMember(18)]
	public EInventory.AwardType award_type2; // 0x68
	[ProtoMember(19)]
	public uint award_id2; // 0x6C
	[ProtoMember(20)]
	public uint award_num2; // 0x70
	[ProtoMember(21)]
	public EInventory.AwardType award_type3; // 0x74
	[ProtoMember(22)]
	public uint award_id3; // 0x78
	[ProtoMember(23)]
	public uint award_num3; // 0x7C
	[ProtoMember(24)]
	public uint award_time; // 0x80
	[ProtoMember(25)]
	public uint award_time2; // 0x84
	[ProtoMember(26)]
	public uint award_time3; // 0x88
	[ProtoMember(27)]
	public bool is_ep_only; // 0x8C
	[ProtoMember(28)]
	public bool is_team_share; // 0x8D
	[ProtoMember(29)]
	public uint challenge_group; // 0x90
	[ProtoMember(30, IsPacked = true)]
	public uint[] game_modes; // 0x98
	[DefaultValue("")]
	[ProtoMember(31)]
	public string go_pos; // 0xA0
	[ProtoMember(32)]
	public uint condition_type; // 0xA8
	[DefaultValue("")]
	[ProtoMember(33)]
	public string challenge_name; // 0xB0
	[ProtoMember(34)]
	public uint is_rank_task; // 0xB8
	[ProtoMember(35)]
	public bool support_ugc_match; // 0xBC
	[ProtoMember(36)]
	public uint clan_activeness; // 0xC0
	[ProtoMember(37, IsPacked = true)]
	public uint[] match_modes; // 0xC8

	// Methods

	// RVA: 0x3EBEF0C Offset: 0x3EBEF0C VA: 0x3EBEF0C
	public void .ctor() { }

	// RVA: 0x3EBEFF4 Offset: 0x3EBEFF4 VA: 0x3EBEFF4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
