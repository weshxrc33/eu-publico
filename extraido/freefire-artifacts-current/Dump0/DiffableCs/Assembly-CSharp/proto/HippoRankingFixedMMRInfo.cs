// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoRankingFixedMMRInfo // TypeDefIndex: 7287
{

	// Fields
	[ProtoMember(1)]
	public List<HippoRankingMMRPerformanceFixInfo> performance_fix; // 0x10
	[ProtoMember(2)]
	public List<RankingMMRPreGroupFixInfo> pre_group_fix_info; // 0x18
	[ProtoMember(3)]
	public List<HippoRankingMMRMultiModeFixInfo> multi_mode_fix_info; // 0x20

	// Methods

	// RVA: 0x3A8FA24 Offset: 0x3A8FA24 VA: 0x3A8FA24
	public void .ctor() { }
}
