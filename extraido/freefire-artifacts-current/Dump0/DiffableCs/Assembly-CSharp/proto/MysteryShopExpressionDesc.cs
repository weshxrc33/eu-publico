// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MysteryShopExpressionDesc : IMessage // TypeDefIndex: 10447
{

	// Fields
	[ProtoMember(1)]
	public uint mystery_shop_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string discount_cdn; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string shop_enter_icon; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string web_link; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string web_link_cdn; // 0x30
	[ProtoMember(6)]
	public long start_timestamp; // 0x38
	[ProtoMember(7)]
	public long end_timestamp; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string language; // 0x48
	[ProtoMember(9)]
	public bool mab_switch; // 0x50
	[ProtoMember(10)]
	public uint sort_id; // 0x54
	[DefaultValue("")]
	[ProtoMember(11)]
	public string table_sprite; // 0x58
	[ProtoMember(12)]
	[DefaultValue("")]
	public string table_name; // 0x60
	[ProtoMember(13)]
	[DefaultValue("")]
	public string select_line; // 0x68
	[ProtoMember(14)]
	public uint theme_change; // 0x70
	[ProtoMember(15)]
	public bool evo_token_switch; // 0x74

	// Methods

	// RVA: 0x3EC59E8 Offset: 0x3EC59E8 VA: 0x3EC59E8
	public void .ctor() { }

	// RVA: 0x3EC5ABC Offset: 0x3EC5ABC VA: 0x3EC5ABC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
