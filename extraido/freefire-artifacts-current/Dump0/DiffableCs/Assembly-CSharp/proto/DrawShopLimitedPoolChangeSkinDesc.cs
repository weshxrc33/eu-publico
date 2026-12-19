// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopLimitedPoolChangeSkinDesc : IMessage // TypeDefIndex: 11077
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string title_ui_fx; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string lobby_entrance_ui_fx; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string big_reward_ui_fx; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string big_reward_drop_ui_fx; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string perm_reward_ui_fx; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string language; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string lobby_entrance_cdn; // 0x48
	[DefaultValue("")]
	[ProtoMember(9)]
	public string lobby_entrance_bubble_cdn; // 0x50
	[ProtoMember(10)]
	[DefaultValue("")]
	public string tab_cdn; // 0x58
	[ProtoMember(11)]
	[DefaultValue("")]
	public string bg_cdn; // 0x60
	[ProtoMember(12)]
	[DefaultValue("")]
	public string goods_bg_cdn; // 0x68
	[ProtoMember(13)]
	[DefaultValue("")]
	public string title_cdn; // 0x70
	[ProtoMember(14)]
	[DefaultValue("")]
	public string rare_gray_bg_cdn; // 0x78
	[ProtoMember(15)]
	[DefaultValue("")]
	public string rare_blue_bg_cdn; // 0x80
	[ProtoMember(16)]
	[DefaultValue("")]
	public string rare_green_bg_cdn; // 0x88
	[DefaultValue("")]
	[ProtoMember(17)]
	public string rare_purple_bg_cdn; // 0x90
	[DefaultValue("")]
	[ProtoMember(18)]
	public string rare_purple_plus_bg_cdn; // 0x98
	[ProtoMember(19)]
	[DefaultValue("")]
	public string rare_orange_bg_cdn; // 0xA0
	[ProtoMember(20)]
	[DefaultValue("")]
	public string rare_orange_plus_bg_cdn; // 0xA8
	[DefaultValue("")]
	[ProtoMember(21)]
	public string rare_red_plus_bg_cdn; // 0xB0
	[DefaultValue("")]
	[ProtoMember(22)]
	public string big_reward_purple_bg_cdn; // 0xB8
	[ProtoMember(23)]
	[DefaultValue("")]
	public string big_reward_purple_plus_bg_cdn; // 0xC0
	[ProtoMember(24)]
	[DefaultValue("")]
	public string big_reward_orange_bg_cdn; // 0xC8
	[DefaultValue("")]
	[ProtoMember(25)]
	public string big_reward_orange_plus_bg_cdn; // 0xD0
	[DefaultValue("")]
	[ProtoMember(26)]
	public string big_reward_red_bg_cdn; // 0xD8
	[ProtoMember(27)]
	[DefaultValue("")]
	public string pool_bg_cdn; // 0xE0
	[ProtoMember(28)]
	[DefaultValue("")]
	public string notice_cdn; // 0xE8
	[DefaultValue("")]
	[ProtoMember(29)]
	public string buy_btn_cdn; // 0xF0

	// Methods

	// RVA: 0x40B23D4 Offset: 0x40B23D4 VA: 0x40B23D4
	public void .ctor() { }

	// RVA: 0x40B25E8 Offset: 0x40B25E8 VA: 0x40B25E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
