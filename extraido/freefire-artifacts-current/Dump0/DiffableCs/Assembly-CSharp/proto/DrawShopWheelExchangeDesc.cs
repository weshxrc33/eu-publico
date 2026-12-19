// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DrawShopWheelExchangeDesc : IMessage // TypeDefIndex: 11082
{

	// Fields
	[ProtoMember(1)]
	public uint draw_shop_id; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x14
	[ProtoMember(3)]
	public uint item_id; // 0x18
	[ProtoMember(4)]
	public uint item_num; // 0x1C
	[ProtoMember(5)]
	public uint item_duration; // 0x20
	[ProtoMember(6)]
	public uint sort_id; // 0x24
	[ProtoMember(7)]
	public uint limited_purchase_times; // 0x28
	[ProtoMember(8)]
	public uint each_token_diamonds; // 0x2C
	[ProtoMember(9)]
	public uint exchange_item; // 0x30
	[ProtoMember(10)]
	public uint exchange_num; // 0x34
	[ProtoMember(11)]
	public uint quick_show; // 0x38

	// Methods

	// RVA: 0x40B3050 Offset: 0x40B3050 VA: 0x40B3050
	public void .ctor() { }

	// RVA: 0x40B3058 Offset: 0x40B3058 VA: 0x40B3058 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
