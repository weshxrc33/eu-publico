// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OptionalBundleShowData : IMessage // TypeDefIndex: 7807
{

	// Fields
	[ProtoMember(1)]
	public uint option_order; // 0x10
	[ProtoMember(2)]
	public EInventory.AwardType award_type; // 0x14
	[ProtoMember(3)]
	public uint award_id; // 0x18
	[ProtoMember(4)]
	public uint award_num; // 0x1C
	[ProtoMember(5)]
	public uint award_time; // 0x20
	[ProtoMember(6)]
	public EInventory.AwardType return_type; // 0x24
	[ProtoMember(7)]
	public uint return_id; // 0x28
	[ProtoMember(8)]
	public uint return_num; // 0x2C
	[ProtoMember(9)]
	public bool is_preview; // 0x30
	[ProtoMember(10)]
	public uint preview_avatar; // 0x34
	[ProtoMember(11)]
	public uint default_male_role; // 0x38
	[ProtoMember(12)]
	public uint default_female_role; // 0x3C
	[ProtoMember(13)]
	public uint original_price; // 0x40

	// Methods

	// RVA: 0x3B99508 Offset: 0x3B99508 VA: 0x3B99508
	public void .ctor() { }

	// RVA: 0x3B99510 Offset: 0x3B99510 VA: 0x3B99510 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
