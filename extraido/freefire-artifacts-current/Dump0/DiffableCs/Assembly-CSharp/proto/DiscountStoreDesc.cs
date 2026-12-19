// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DiscountStoreDesc : IMessage // TypeDefIndex: 10435
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint loop_id; // 0x14
	[ProtoMember(3)]
	public uint refresh_id; // 0x18
	[ProtoMember(4)]
	public uint item_id; // 0x1C
	[ProtoMember(5)]
	public uint coins_price; // 0x20
	[ProtoMember(6)]
	public uint gems_price; // 0x24
	[ProtoMember(7)]
	public float discount_value; // 0x28
	[ProtoMember(8)]
	public uint limited_purchase_times; // 0x2C
	[ProtoMember(9)]
	public uint purchase_times; // 0x30
	[ProtoMember(10)]
	public uint award_time; // 0x34

	// Methods

	// RVA: 0x3EC4F7C Offset: 0x3EC4F7C VA: 0x3EC4F7C
	public void .ctor() { }

	// RVA: 0x3EC4F84 Offset: 0x3EC4F84 VA: 0x3EC4F84 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
