// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RankingFixedMMRInfo // TypeDefIndex: 7282
{

	// Fields
	[ProtoMember(1)]
	public uint scaled_mmr; // 0x10
	[ProtoMember(2)]
	public int streak_fix; // 0x14
	[ProtoMember(3)]
	public int performance_fix; // 0x18
	[ProtoMember(4)]
	public List<RankingMMRPreGroupFixInfo> pre_group_fix_info; // 0x20
	[ProtoMember(5)]
	public List<RankingMMRMultiModeFixInfo> multi_mode_fix_info; // 0x28

	// Methods

	// RVA: 0x3A8F924 Offset: 0x3A8F924 VA: 0x3A8F924
	public void .ctor() { }
}
