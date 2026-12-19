// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDrawShopGetTowerProbabilityReq // TypeDefIndex: 10001
{

	// Fields
	[ProtoMember(1)]
	public uint shop_id; // 0x10
	[ProtoMember(2)]
	public ProbabilityType probability_type; // 0x14
	[ProtoMember(3)]
	public bool show_all_probability; // 0x18

	// Methods

	// RVA: 0x3DB90C8 Offset: 0x3DB90C8 VA: 0x3DB90C8
	public void .ctor() { }
}
