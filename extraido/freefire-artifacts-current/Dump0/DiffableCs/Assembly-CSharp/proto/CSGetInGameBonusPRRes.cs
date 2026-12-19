// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetInGameBonusPRRes // TypeDefIndex: 7874
{

	// Fields
	[ProtoMember(1)]
	public List<RareProbability> rare_pr; // 0x10
	[ProtoMember(2)]
	public List<ItemProbability> item_pr; // 0x18
	[ProtoMember(3)]
	public List<AwardTypeProbability> award_type_pr; // 0x20
	[ProtoMember(4)]
	public ProbabilityType probability_type; // 0x28

	// Methods

	// RVA: 0x3B9D7D4 Offset: 0x3B9D7D4 VA: 0x3B9D7D4
	public void .ctor() { }
}
