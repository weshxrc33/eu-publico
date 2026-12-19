// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AreaLeaderboardInfoWithTitle // TypeDefIndex: 9511
{

	// Fields
	[ProtoMember(3)]
	public List<RankingPlayerTitleInfo> titles; // 0x10
	[ProtoMember(4)]
	public List<AreaLeaderboardInfo> leaderboards; // 0x18
	[ProtoMember(5)]
	public bool is_first_title_receive; // 0x20

	// Methods

	// RVA: 0x3DAD7E0 Offset: 0x3DAD7E0 VA: 0x3DAD7E0
	public void .ctor() { }
}
