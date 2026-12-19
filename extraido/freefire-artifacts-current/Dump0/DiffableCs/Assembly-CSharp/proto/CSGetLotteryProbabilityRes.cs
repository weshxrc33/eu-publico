// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLotteryProbabilityRes // TypeDefIndex: 8209
{

	// Fields
	[ProtoMember(1)]
	public List<RareProbability> rare_pr; // 0x10
	[ProtoMember(2)]
	public List<LevelProbability> level_pr; // 0x18
	[ProtoMember(3)]
	public ProbabilityType probability_type; // 0x20

	// Methods

	// RVA: 0x3BAAD54 Offset: 0x3BAAD54 VA: 0x3BAAD54
	public void .ctor() { }
}
