// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchStatsRes // TypeDefIndex: 2231
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong match_id; // 0x18
	[ProtoMember(5)]
	public uint level_before; // 0x20
	[ProtoMember(6)]
	public uint level_after; // 0x24
	[ProtoMember(7)]
	public byte[] income; // 0x28
	[ProtoMember(8)]
	public byte[] match_stats; // 0x30
	[ProtoMember(9)]
	public uint group_mode; // 0x38
	[ProtoMember(10)]
	public HuntingGroundRecords hg_record_before; // 0x40
	[ProtoMember(11)]
	public HuntingGroundLikePVERecords hgl_pve_record_before; // 0x48
	[ProtoMember(12)]
	public byte[] match_stats_brief; // 0x50
	[ProtoMember(13)]
	public byte[] cs_match_stats_brief; // 0x58
	[ProtoMember(14)]
	public HippoMatchStatsBrief hippo_match_stats_brief; // 0x60

	// Methods

	// RVA: 0x220E490 Offset: 0x220E490 VA: 0x220E490
	public void .ctor() { }
}
