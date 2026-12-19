// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLimitedChestProbabilityRes // TypeDefIndex: 9012
{

	// Fields
	[ProtoMember(1)]
	public List<RareProbability> rare_pr; // 0x10
	[ProtoMember(2)]
	public List<LevelProbability> level_pr; // 0x18
	[ProtoMember(3)]
	public ProbabilityType probability_type; // 0x20
	[ProtoMember(4)]
	public List<AwardTypeProbability> award_type_pr; // 0x28

	// Methods

	// RVA: 0x3CA954C Offset: 0x3CA954C VA: 0x3CA954C
	public void .ctor() { }
}
