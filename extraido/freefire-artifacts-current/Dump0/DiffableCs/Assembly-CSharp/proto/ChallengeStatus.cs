// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChallengeStatus : IMessage // TypeDefIndex: 8258
{

	// Fields
	[ProtoMember(1)]
	public uint challenge_id; // 0x10
	[ProtoMember(2)]
	public EPTarget_Status status; // 0x14
	[ProtoMember(3)]
	public uint update_time; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] role_condition; // 0x20
	[ProtoMember(5)]
	public uint count_type; // 0x28
	[ProtoMember(7)]
	public uint player_count; // 0x2C
	[ProtoMember(8)]
	public List<ChallengeCdt> conditions; // 0x30
	[ProtoMember(10)]
	public uint date; // 0x38
	[ProtoMember(11)]
	public uint challenge_type; // 0x3C
	[ProtoMember(12)]
	public uint special_challenge; // 0x40
	[ProtoMember(13)]
	public uint daily_count; // 0x44
	[ProtoMember(14)]
	public bool is_daily_quest; // 0x48
	[ProtoMember(15)]
	public bool is_unfinished_daily_quest; // 0x49
	[ProtoMember(16)]
	public uint max_daily_count; // 0x4C
	[ProtoMember(17)]
	public uint week_id; // 0x50
	[ProtoMember(18, IsPacked = true)]
	public uint[] game_modes; // 0x58
	[ProtoMember(19)]
	public uint original_challenge_id; // 0x60
	[ProtoMember(20)]
	public bool support_ugc_match; // 0x64
	[ProtoMember(21, IsPacked = true)]
	public uint[] match_modes; // 0x68

	// Methods

	// RVA: 0x3BAF110 Offset: 0x3BAF110 VA: 0x3BAF110
	public void .ctor() { }

	// RVA: 0x3BAF19C Offset: 0x3BAF19C VA: 0x3BAF19C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
