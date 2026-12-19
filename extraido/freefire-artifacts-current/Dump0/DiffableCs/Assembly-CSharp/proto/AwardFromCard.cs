// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AwardFromCard // TypeDefIndex: 10471
{

	// Fields
	[ProtoMember(1)]
	public uint weight; // 0x10
	[ProtoMember(2)]
	public EInventory.AwardType award_type; // 0x14
	[ProtoMember(3)]
	public uint award_id; // 0x18
	[ProtoMember(4)]
	public uint award_num; // 0x1C
	[ProtoMember(5)]
	public uint award_level; // 0x20
	[ProtoMember(6)]
	public uint from_card_rank; // 0x24

	// Methods

	// RVA: 0x3EC6EF0 Offset: 0x3EC6EF0 VA: 0x3EC6EF0
	public void .ctor() { }
}
