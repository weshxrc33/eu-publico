// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingFixedMMRInfo // TypeDefIndex: 7307
{

	// Fields
	[ProtoMember(1)]
	public int win_rate_fix; // 0x10
	[ProtoMember(2)]
	public int streak_fix; // 0x14
	[ProtoMember(3)]
	public int performance_fix; // 0x18
	[ProtoMember(4)]
	public List<RankingMMRPreGroupFixInfo> pre_group_fix_info; // 0x20
	[ProtoMember(5)]
	public List<CSRankingMMRMultiModeFixInfo> multi_mode_fix_info; // 0x28
	[ProtoMember(6)]
	public List<PlayerLevelMMRFixInfo> level_fix_info; // 0x30

	// Methods

	// RVA: 0x3A90348 Offset: 0x3A90348 VA: 0x3A90348
	public void .ctor() { }
}
