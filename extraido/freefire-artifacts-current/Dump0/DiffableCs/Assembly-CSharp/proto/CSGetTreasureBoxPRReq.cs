// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetTreasureBoxPRReq // TypeDefIndex: 7870
{

	// Fields
	[ProtoMember(1)]
	public uint treasure_id; // 0x10
	[ProtoMember(2)]
	public uint box_type; // 0x14
	[ProtoMember(3)]
	public ProbabilityType probability_type; // 0x18
	[ProtoMember(4)]
	public bool is_open; // 0x1C

	// Methods

	// RVA: 0x3B9D688 Offset: 0x3B9D688 VA: 0x3B9D688
	public void .ctor() { }
}
