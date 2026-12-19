// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLuckyWheelDesc // TypeDefIndex: 8793
{

	// Fields
	[ProtoMember(1)]
	public uint wheel_id; // 0x10
	[ProtoMember(2)]
	public long start_time_stamp; // 0x18
	[ProtoMember(3)]
	public long end_time_stamp; // 0x20
	[ProtoMember(4)]
	public uint total_free_refresh_times; // 0x28
	[ProtoMember(7)]
	public uint refresh_currency_amount; // 0x2C
	[ProtoMember(8)]
	public bool is_show_weight; // 0x30
	[ProtoMember(9)]
	public List<CSLuckyWheelDiscountDesc> discount_desc_list; // 0x38
	[ProtoMember(10)]
	public List<CSLuckyWheelShopItemDesc> shop_item_desc_list; // 0x40

	// Methods

	// RVA: 0x3CA1C54 Offset: 0x3CA1C54 VA: 0x3CA1C54
	public void .ctor() { }
}
