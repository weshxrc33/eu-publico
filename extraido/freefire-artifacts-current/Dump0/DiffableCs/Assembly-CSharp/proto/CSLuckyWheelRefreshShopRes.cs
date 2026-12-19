// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLuckyWheelRefreshShopRes // TypeDefIndex: 8800
{

	// Fields
	[ProtoMember(1)]
	public uint remain_free_refresh_times; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] current_shop_item_id_list; // 0x18
	[ProtoMember(3)]
	public bool curr_fully_owned; // 0x20

	// Methods

	// RVA: 0x3CA1E3C Offset: 0x3CA1E3C VA: 0x3CA1E3C
	public void .ctor() { }
}
