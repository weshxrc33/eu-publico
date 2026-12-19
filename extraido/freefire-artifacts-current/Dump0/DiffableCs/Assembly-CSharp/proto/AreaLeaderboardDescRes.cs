// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AreaLeaderboardDescRes // TypeDefIndex: 9509
{

	// Fields
	[ProtoMember(1)]
	public List<RegionAreaLeaderboardDesc> region_leaderboard_desc; // 0x10
	[ProtoMember(2)]
	public List<AreaLeaderboardAwardDesc> awards; // 0x18
	[ProtoMember(3)]
	public List<AreaLeaderboardTitleDesc> titles; // 0x20
	[ProtoMember(4)]
	public List<RegionLeaderboardAwardDesc> region_awards; // 0x28

	// Methods

	// RVA: 0x3DAD650 Offset: 0x3DAD650 VA: 0x3DAD650
	public void .ctor() { }
}
