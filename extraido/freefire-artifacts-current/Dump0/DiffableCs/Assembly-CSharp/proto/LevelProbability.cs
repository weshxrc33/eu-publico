// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LevelProbability // TypeDefIndex: 6797
{

	// Fields
	[ProtoMember(1)]
	public ELottery.WeightType level; // 0x10
	[ProtoMember(2)]
	public List<RareProbability> rare_prs; // 0x18
	[ProtoMember(3)]
	public List<ItemProbability> item_prs; // 0x20
	[ProtoMember(4)]
	public List<AwardTypeProbability> award_type_pr; // 0x28
	[ProtoMember(5)]
	public uint round; // 0x30

	// Methods

	// RVA: 0x3A87638 Offset: 0x3A87638 VA: 0x3A87638
	public void .ctor() { }
}
