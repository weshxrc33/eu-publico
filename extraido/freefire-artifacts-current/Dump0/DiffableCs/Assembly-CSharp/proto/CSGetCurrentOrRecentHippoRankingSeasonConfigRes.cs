// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCurrentOrRecentHippoRankingSeasonConfigRes : IMessage // TypeDefIndex: 9570
{

	// Fields
	[ProtoMember(1)]
	public HippoCrisisSeasonInfoDesc season_info; // 0x10
	[ProtoMember(2)]
	public List<HippoCrisisRankAwardDesc> awards; // 0x18

	// Methods

	// RVA: 0x3DAEC04 Offset: 0x3DAEC04 VA: 0x3DAEC04
	public void .ctor() { }

	// RVA: 0x3DAEC90 Offset: 0x3DAEC90 VA: 0x3DAEC90 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
