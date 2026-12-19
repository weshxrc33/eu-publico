// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandCollectionValueRewardDesc : IMessage // TypeDefIndex: 10251
{

	// Fields
	[ProtoMember(1)]
	public uint brand_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_condition_id; // 0x14
	[ProtoMember(3)]
	public uint unlock_condition; // 0x18
	[ProtoMember(4)]
	public uint award_id; // 0x1C
	[ProtoMember(5)]
	public uint award_num; // 0x20
	[ProtoMember(6)]
	public EInventory.AwardType award_type; // 0x24
	[ProtoMember(7)]
	public uint expire_time; // 0x28

	// Methods

	// RVA: 0x3DBD83C Offset: 0x3DBD83C VA: 0x3DBD83C
	public void .ctor() { }

	// RVA: 0x3DBD844 Offset: 0x3DBD844 VA: 0x3DBD844 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
