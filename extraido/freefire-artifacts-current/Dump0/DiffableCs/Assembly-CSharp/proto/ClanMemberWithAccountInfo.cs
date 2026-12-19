// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanMemberWithAccountInfo // TypeDefIndex: 7981
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic basic_info; // 0x10
	[ProtoMember(3)]
	public ulong clan_id; // 0x18
	[ProtoMember(4)]
	public uint member_type; // 0x20
	[ProtoMember(5)]
	public ulong join_at; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string region; // 0x30
	[ProtoMember(7)]
	public uint honor_point; // 0x38
	[ProtoMember(8)]
	public uint race_point; // 0x3C
	[ProtoMember(9)]
	public ulong last_gain_rp_at; // 0x40
	[ProtoMember(10)]
	public uint week_activeness; // 0x48
	[ProtoMember(11)]
	public uint total_activeness; // 0x4C
	[ProtoMember(12)]
	public uint guild_war_total_point; // 0x50
	[ProtoMember(13)]
	public uint personal_week_activeness; // 0x54
	[ProtoMember(14)]
	public List<TimeRange> privilege_time_ranges; // 0x58

	// Methods

	// RVA: 0x3BA2B44 Offset: 0x3BA2B44 VA: 0x3BA2B44
	public void .ctor() { }
}
