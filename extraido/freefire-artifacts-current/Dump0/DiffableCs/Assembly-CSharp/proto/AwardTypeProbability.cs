// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AwardTypeProbability // TypeDefIndex: 6800
{

	// Fields
	[ProtoMember(1)]
	public EInventory.AwardType award_type; // 0x10
	[ProtoMember(2)]
	public uint award_num; // 0x14
	[ProtoMember(3)]
	public uint probability; // 0x18
	[ProtoMember(4)]
	public uint jackpot_id; // 0x1C

	// Methods

	// RVA: 0x3A8777C Offset: 0x3A8777C VA: 0x3A8777C
	public void .ctor() { }
}
