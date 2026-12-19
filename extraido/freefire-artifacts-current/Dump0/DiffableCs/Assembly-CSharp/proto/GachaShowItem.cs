// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GachaShowItem : IMessage // TypeDefIndex: 8224
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[ProtoMember(2)]
	public bool is_show; // 0x14
	[ProtoMember(5)]
	public EInventory.AwardType item_type; // 0x18
	[ProtoMember(6)]
	public uint item_num; // 0x1C
	[ProtoMember(7)]
	public uint reward_level; // 0x20
	[ProtoMember(8)]
	public uint turntable_props_type; // 0x24
	[ProtoMember(9)]
	public float drop_up_ratio; // 0x28
	[ProtoMember(10)]
	public bool is_drop_up_buffed; // 0x2C
	[ProtoMember(11)]
	public uint id; // 0x30
	[ProtoMember(12)]
	public uint item_duration; // 0x34
	[ProtoMember(13)]
	public bool token_flag; // 0x38
	[ProtoMember(15)]
	public ELottery.RareType rare_item; // 0x3C
	[ProtoMember(16)]
	public bool is_remove; // 0x40
	[ProtoMember(17)]
	public uint round; // 0x44
	[ProtoMember(18)]
	public uint item_copy_count; // 0x48
	[ProtoMember(19)]
	public ESharedGacha.RareType shared_gacha_rare_item; // 0x4C
	[ProtoMember(20)]
	public bool is_congrats; // 0x50

	// Methods

	// RVA: 0x3BAD2C0 Offset: 0x3BAD2C0 VA: 0x3BAD2C0
	public void .ctor() { }

	// RVA: 0x3BAD2C8 Offset: 0x3BAD2C8 VA: 0x3BAD2C8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
