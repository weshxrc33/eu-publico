// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingCertificationChange // TypeDefIndex: 7468
{

	// Fields
	[ProtoMember(1)]
	public RankingCertificationRecord before; // 0x10
	[ProtoMember(2)]
	public RankingCertificationRecord after; // 0x18
	[ProtoMember(3)]
	public bool is_near_next_medal; // 0x20
	[ProtoMember(4)]
	public bool is_rank_stage_reset; // 0x21
	[ProtoMember(5)]
	public bool disable_rematch; // 0x22
	[ProtoMember(6)]
	public ERankingCertification.RatingSkipReason rating_skip_reason; // 0x24

	// Methods

	// RVA: 0x3A93460 Offset: 0x3A93460 VA: 0x3A93460
	public void .ctor() { }
}
