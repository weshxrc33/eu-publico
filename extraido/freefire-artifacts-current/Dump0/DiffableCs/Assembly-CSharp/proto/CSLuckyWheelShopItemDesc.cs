// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLuckyWheelShopItemDesc // TypeDefIndex: 8798
{

	// Fields
	[ProtoMember(1)]
	public uint shop_item_id; // 0x10
	[ProtoMember(2)]
	public EInventory.AwardType item_type; // 0x14
	[ProtoMember(3)]
	public uint item_id; // 0x18
	[ProtoMember(4)]
	public uint item_num; // 0x1C
	[ProtoMember(5)]
	public uint item_duration; // 0x20
	[ProtoMember(6)]
	public uint item_original_price; // 0x24
	[ProtoMember(7)]
	public EInventory.AwardType repeated_item_type; // 0x28
	[ProtoMember(8)]
	public uint repeated_item_id; // 0x2C
	[ProtoMember(9)]
	public uint repeated_item_num; // 0x30
	[ProtoMember(10)]
	public bool is_hot; // 0x34
	[ProtoMember(11)]
	public bool is_big_prize; // 0x35

	// Methods

	// RVA: 0x3CA1E2C Offset: 0x3CA1E2C VA: 0x3CA1E2C
	public void .ctor() { }
}
