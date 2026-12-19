// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMysteryShopProbabilityReq // TypeDefIndex: 8390
{

	// Fields
	[ProtoMember(1)]
	public uint shop_id; // 0x10
	[ProtoMember(2)]
	public ProbabilityType probability_type; // 0x14
	[ProtoMember(3)]
	public bool is_open; // 0x18

	// Methods

	// RVA: 0x3C978B4 Offset: 0x3C978B4 VA: 0x3C978B4
	public void .ctor() { }
}
