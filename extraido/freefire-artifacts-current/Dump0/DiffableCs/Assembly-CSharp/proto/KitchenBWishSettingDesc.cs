// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class KitchenBWishSettingDesc // TypeDefIndex: 10838
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint cost_cnt; // 0x14
	[ProtoMember(3)]
	public uint single_wish_points; // 0x18
	[ProtoMember(4)]
	public uint double_wish_points; // 0x1C
	[ProtoMember(5)]
	public uint triple_wish_points; // 0x20
	[ProtoMember(6)]
	public List<AwardDesc> extra_award; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string emoji_first_stage; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string emoji_second_stage; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string emoji_third_stage; // 0x40
	[ProtoMember(10)]
	public uint process_first_stage; // 0x48
	[ProtoMember(11)]
	public uint process_second_stage; // 0x4C
	[ProtoMember(12)]
	public uint process_third_stage; // 0x50

	// Methods

	// RVA: 0x40A6E5C Offset: 0x40A6E5C VA: 0x40A6E5C
	public void .ctor() { }
}
