// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SelectedItems : IMessage // TypeDefIndex: 7803
{

	// Fields
	[ProtoMember(1)]
	public uint avatar_id; // 0x10
	[ProtoMember(2)]
	public uint skin_color; // 0x14
	[ProtoMember(3, IsPacked = true)]
	public uint[] clothes; // 0x18
	[ProtoMember(4)]
	public List<LoadoutInfo> loadouts; // 0x20
	[ProtoMember(5)]
	public uint banner_id; // 0x28
	[ProtoMember(6)]
	public uint head_pic; // 0x2C
	[ProtoMember(7, IsPacked = true)]
	public uint[] slots; // 0x30
	[ProtoMember(8)]
	public ChoosedEmotes emotes; // 0x38
	[ProtoMember(9, IsPacked = true)]
	public uint[] shows; // 0x40
	[ProtoMember(10)]
	public uint pve_primary_weapon_skin; // 0x48
	[ProtoMember(11, IsPacked = true)]
	public uint[] ranking_cards; // 0x50
	[ProtoMember(12)]
	public uint pin_id; // 0x58
	[ProtoMember(13)]
	public uint game_bag_show; // 0x5C
	[ProtoMember(14)]
	public List<RandomSlotInfo> random_slots; // 0x60
	[ProtoMember(15)]
	public uint title; // 0x68
	[ProtoMember(16)]
	public QuickMsgSettings quick_msg_settings; // 0x70
	[ProtoMember(17)]
	public List<PveSlotInfo> pve_slots; // 0x78
	[ProtoMember(18, IsPacked = true)]
	public uint[] collection_actions; // 0x80
	[ProtoMember(19, IsPacked = true)]
	public uint[] collection_skill_skins; // 0x88
	[ProtoMember(20)]
	public uint load_out_v2; // 0x90
	[ProtoMember(21, IsPacked = true)]
	public uint[] final_shots; // 0x98
	[ProtoMember(22)]
	public uint super_emote; // 0xA0
	[ProtoMember(23)]
	public uint loading_card; // 0xA4
	[ProtoMember(24)]
	public List<RandomSkinInfo> random_skins; // 0xA8
	[ProtoMember(25)]
	public uint avatar_frame; // 0xB0
	[ProtoMember(26)]
	public uint finish_move; // 0xB4
	[ProtoMember(27, IsPacked = true)]
	public uint[] collection_custom_slots; // 0xB8
	[ProtoMember(28)]
	public uint mvp_info_board; // 0xC0
	[ProtoMember(29)]
	public uint mvp_head_sign; // 0xC4

	// Methods

	// RVA: 0x3B982FC Offset: 0x3B982FC VA: 0x3B982FC
	public void .ctor() { }

	// RVA: 0x3B98484 Offset: 0x3B98484 VA: 0x3B98484 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
