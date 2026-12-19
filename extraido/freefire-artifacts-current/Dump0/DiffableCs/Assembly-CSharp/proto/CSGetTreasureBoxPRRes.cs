// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTreasureBoxPRRes // TypeDefIndex: 7871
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

	// RVA: 0x3B9D690 Offset: 0x3B9D690 VA: 0x3B9D690
	public void .ctor() { }
}
