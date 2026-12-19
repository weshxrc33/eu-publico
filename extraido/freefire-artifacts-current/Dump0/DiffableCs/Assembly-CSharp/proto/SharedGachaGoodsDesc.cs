// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaGoodsDesc // TypeDefIndex: 11112
{

	// Fields
	[ProtoMember(1)]
	public uint jackpot; // 0x10
	[ProtoMember(2)]
	public uint unique_id; // 0x14
	[ProtoMember(3)]
	public EInventory.AwardType item_type; // 0x18
	[ProtoMember(4)]
	public uint item_id; // 0x1C
	[DefaultValue("")]
	[ProtoMember(5)]
	public string item_name; // 0x20
	[ProtoMember(6)]
	public uint item_num; // 0x28
	[ProtoMember(7)]
	public uint item_copy_count; // 0x2C
	[ProtoMember(8)]
	public uint item_duration; // 0x30
	[ProtoMember(9)]
	public ESharedGacha.RareType rare_item; // 0x34
	[ProtoMember(10)]
	public uint owned_change_item_type; // 0x38
	[ProtoMember(11)]
	public uint owned_change_item_id; // 0x3C
	[ProtoMember(12)]
	public uint owned_change_item_num; // 0x40
	[ProtoMember(13)]
	public bool is_congrats; // 0x44

	// Methods

	// RVA: 0x41B1A64 Offset: 0x41B1A64 VA: 0x41B1A64
	public void .ctor() { }
}
