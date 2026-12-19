// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaPriceDesc // TypeDefIndex: 11109
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public uint once_price; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] exchange_item_id; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] exchange_item_id2; // 0x28
	[ProtoMember(6)]
	public List<ChestMultiPrice> multi_price_list; // 0x30
	[ProtoMember(7)]
	public uint exchange_once_num; // 0x38
	[ProtoMember(8)]
	public uint exchange_once_num2; // 0x3C

	// Methods

	// RVA: 0x41B1850 Offset: 0x41B1850 VA: 0x41B1850
	public void .ctor() { }
}
