// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LegendClothUnlockDesc // TypeDefIndex: 10248
{

	// Fields
	[ProtoMember(1)]
	public uint set_id; // 0x10
	[ProtoMember(2)]
	public uint unlock_level; // 0x14
	[ProtoMember(3)]
	public uint legend_cloth_id; // 0x18
	[ProtoMember(4)]
	public EInventory.LegendClothCdtType cdt_type; // 0x1C
	[ProtoMember(5)]
	public uint cdt_value; // 0x20
	[ProtoMember(6)]
	public uint unlock_lead_emote; // 0x24
	[ProtoMember(7)]
	public uint unlock_booyah_emote; // 0x28
	[ProtoMember(8)]
	public uint arrive_anim_id; // 0x2C
	[ProtoMember(9)]
	public uint collection_transform_id; // 0x30
	[ProtoMember(10)]
	public uint double_emote_id; // 0x34
	[ProtoMember(11)]
	public uint collection_action_jump_id; // 0x38
	[ProtoMember(12)]
	public uint collection_action_treat_id; // 0x3C
	[ProtoMember(13)]
	public uint collection_action_landing_id; // 0x40
	[ProtoMember(14)]
	public uint collection_action_window_id; // 0x44
	[ProtoMember(15)]
	public uint collection_loading_card_id; // 0x48
	[DefaultValue("")]
	[ProtoMember(16)]
	public string share_cdn; // 0x50
	[ProtoMember(17)]
	public uint is_new; // 0x58
	[ProtoMember(18)]
	public uint collection_action_rescue_id; // 0x5C

	// Methods

	// RVA: 0x3DBD43C Offset: 0x3DBD43C VA: 0x3DBD43C
	public void .ctor() { }
}
