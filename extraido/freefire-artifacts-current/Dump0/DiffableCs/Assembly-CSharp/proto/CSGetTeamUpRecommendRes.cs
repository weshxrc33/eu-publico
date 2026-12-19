// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTeamUpRecommendRes // TypeDefIndex: 9471
{

	// Fields
	[ProtoMember(1)]
	public List<AccountInfoBasic> accounts; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] common_friend_nums; // 0x18
	[ProtoMember(3)]
	public uint recommend_source; // 0x20
	[ProtoMember(4)]
	public List<RankingStatsSummary> ranking_stats; // 0x28

	// Methods

	// RVA: 0x3DAC874 Offset: 0x3DAC874 VA: 0x3DAC874
	public void .ctor() { }
}
