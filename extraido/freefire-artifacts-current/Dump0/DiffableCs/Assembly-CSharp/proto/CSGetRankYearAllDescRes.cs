// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetRankYearAllDescRes // TypeDefIndex: 10099
{

	// Fields
	[ProtoMember(1)]
	public uint season_year_id; // 0x10
	[ProtoMember(2)]
	public List<RankYearChestConfigDesc> chest_configs; // 0x18
	[ProtoMember(3)]
	public List<RankYearChestRewardConfigDesc> reward_configs; // 0x20
	[ProtoMember(4)]
	public List<RankYearChestRewardPoolConfigDesc> reward_pools; // 0x28

	// Methods

	// RVA: 0x3DBA61C Offset: 0x3DBA61C VA: 0x3DBA61C
	public void .ctor() { }
}
