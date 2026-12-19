// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VirtualBrandStoryDesc : IMessage // TypeDefIndex: 10254
{

	// Fields
	[ProtoMember(1)]
	public uint brand_id; // 0x10
	[ProtoMember(2)]
	public uint sort_id; // 0x14
	[ProtoMember(3)]
	public List<string> brand_key_art; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string brand_logo_id; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string brand_introduce; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string brand_slogan; // 0x30
	[ProtoMember(7)]
	public uint go_pos; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x40
	[ProtoMember(9)]
	public List<string> coming_sketch; // 0x48
	[ProtoMember(10)]
	public uint like_award_id; // 0x50
	[ProtoMember(11)]
	public uint award_num; // 0x54
	[ProtoMember(12)]
	public EInventory.AwardType award_type; // 0x58
	[ProtoMember(13)]
	public uint expire_time; // 0x5C
	[ProtoMember(14)]
	public bool coming_sketch_on; // 0x60

	// Methods

	// RVA: 0x3DBDC1C Offset: 0x3DBDC1C VA: 0x3DBDC1C
	public void .ctor() { }

	// RVA: 0x3DBDD28 Offset: 0x3DBDD28 VA: 0x3DBDD28 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
