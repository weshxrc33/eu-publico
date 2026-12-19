// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipInfo // TypeDefIndex: 8463
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public TeamChampionshipInfo team_info; // 0x18
	[ProtoMember(3)]
	public AccountChampionshipInfo account_info; // 0x20
	[ProtoMember(4)]
	public List<ChampionshipWinnerInfo> winnner_infos; // 0x28

	// Methods

	// RVA: 0x3C997B8 Offset: 0x3C997B8 VA: 0x3C997B8
	public void .ctor() { }
}
