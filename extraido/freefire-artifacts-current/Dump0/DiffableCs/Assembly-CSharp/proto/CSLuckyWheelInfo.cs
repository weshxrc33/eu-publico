// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLuckyWheelInfo // TypeDefIndex: 8794
{

	// Fields
	[ProtoMember(1)]
	public uint wheel_id; // 0x10
	[ProtoMember(2)]
	public uint remain_free_refresh_times; // 0x14
	[ProtoMember(3)]
	public List<CSLuckyWheelDiscountInfo> discount_info_list; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] current_shop_item_id_list; // 0x20
	[ProtoMember(5)]
	public List<CSLuckyWheelShopItemInfo> shop_item_info_list; // 0x28

	// Methods

	// RVA: 0x3CA1D34 Offset: 0x3CA1D34 VA: 0x3CA1D34
	public void .ctor() { }
}
