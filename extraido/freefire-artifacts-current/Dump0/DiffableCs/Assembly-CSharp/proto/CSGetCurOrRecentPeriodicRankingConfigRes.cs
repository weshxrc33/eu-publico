// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCurOrRecentPeriodicRankingConfigRes // TypeDefIndex: 9029
{

	// Fields
	[ProtoMember(1)]
	public PeriodicRankingSeasonInfoDesc season_info; // 0x10
	[ProtoMember(2)]
	public List<PeriodicRankAwardsDesc> awards; // 0x18
	[ProtoMember(3)]
	public bool openingState; // 0x20
	[ProtoMember(4)]
	public List<PeriodicProtectionDesc> protections; // 0x28

	// Methods

	// RVA: 0x3CA9944 Offset: 0x3CA9944 VA: 0x3CA9944
	public void .ctor() { }
}
