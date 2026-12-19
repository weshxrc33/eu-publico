// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetLimitedChestProbabilityReq // TypeDefIndex: 9011
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public uint rare_prize_id; // 0x18
	[ProtoMember(4)]
	public uint super_rare_prize_id; // 0x1C
	[ProtoMember(5)]
	public ProbabilityType probability_type; // 0x20
	[ProtoMember(6)]
	public bool is_open; // 0x24
	[DefaultValue("")]
	[ProtoMember(7)]
	public string probability_group; // 0x28

	// Methods

	// RVA: 0x3CA94E8 Offset: 0x3CA94E8 VA: 0x3CA94E8
	public void .ctor() { }
}
