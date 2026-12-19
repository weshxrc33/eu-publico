// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingSeasonMedalDesc : IMessage // TypeDefIndex: 11035
{

	// Fields
	[ProtoMember(1)]
	public bool is_br_rank_open; // 0x10
	[ProtoMember(2)]
	public bool is_cs_rank_open; // 0x11
	[ProtoMember(3)]
	public uint cal_match_count; // 0x14
	[ProtoMember(4)]
	public uint protect_match_count; // 0x18
	[ProtoMember(5)]
	public float silver_medal_point; // 0x1C
	[ProtoMember(6)]
	public float gold_medal_point; // 0x20
	[ProtoMember(7)]
	public float tips_point_threshold; // 0x24
	[ProtoMember(8, IsPacked = true)]
	public uint[] br_reset_rank_stages; // 0x28
	[ProtoMember(9, IsPacked = true)]
	public uint[] cs_reset_rank_stages; // 0x30

	// Methods

	// RVA: 0x40B0788 Offset: 0x40B0788 VA: 0x40B0788
	public void .ctor() { }

	// RVA: 0x40B0790 Offset: 0x40B0790 VA: 0x40B0790 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
