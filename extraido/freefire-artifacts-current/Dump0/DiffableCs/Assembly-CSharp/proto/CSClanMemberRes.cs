// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClanMemberRes // TypeDefIndex: 7971
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	public ulong member_id; // 0x18
	[ProtoMember(3)]
	public uint member_type; // 0x20
	[ProtoMember(4)]
	public ulong join_at; // 0x28
	[ProtoMember(5)]
	public uint honor_point; // 0x30
	[ProtoMember(6)]
	public uint race_point; // 0x34
	[ProtoMember(7)]
	public ulong last_gain_rp_at; // 0x38
	[ProtoMember(8)]
	public uint week_activeness; // 0x40
	[ProtoMember(9)]
	public uint total_activeness; // 0x44
	[ProtoMember(10)]
	public uint guild_war_total_point; // 0x48
	[ProtoMember(11)]
	public uint personal_week_activeness; // 0x4C
	[ProtoMember(12)]
	public List<TimeRange> privilege_time_ranges; // 0x50

	// Methods

	// RVA: 0x3BA27F4 Offset: 0x3BA27F4 VA: 0x3BA27F4
	public void .ctor() { }
}
