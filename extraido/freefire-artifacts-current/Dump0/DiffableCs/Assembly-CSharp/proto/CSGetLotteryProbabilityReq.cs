// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLotteryProbabilityReq // TypeDefIndex: 8208
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public ProbabilityType probability_type; // 0x18
	[ProtoMember(4)]
	public bool is_open; // 0x1C
	[ProtoMember(5, IsPacked = true)]
	public uint[] rounds; // 0x20
	[DefaultValue("")]
	[ProtoMember(6)]
	public string probability_group; // 0x28

	// Methods

	// RVA: 0x3BAACF0 Offset: 0x3BAACF0 VA: 0x3BAACF0
	public void .ctor() { }
}
