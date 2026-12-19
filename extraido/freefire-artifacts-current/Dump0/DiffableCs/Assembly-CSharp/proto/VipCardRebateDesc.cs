// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VipCardRebateDesc : IMessage // TypeDefIndex: 10728
{

	// Fields
	[ProtoMember(1)]
	public uint rebate_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public List<EVipCard.RebateType> type; // 0x18
	[ProtoMember(3)]
	public uint start_time; // 0x20
	[ProtoMember(4)]
	public uint end_time; // 0x24
	[ProtoMember(5)]
	public uint purchase_times; // 0x28
	[ProtoMember(6)]
	public uint gem_return; // 0x2C
	[ProtoMember(7)]
	public float price; // 0x30
	[ProtoMember(8)]
	public float discount_price; // 0x34
	[ProtoMember(9)]
	[DefaultValue("")]
	public string product_identifier; // 0x38
	[ProtoMember(10)]
	public bool is_drop_from_iap; // 0x40
	[ProtoMember(11)]
	public uint warn_time; // 0x44
	[DefaultValue("")]
	[ProtoMember(12)]
	public string cdn; // 0x48
	[ProtoMember(13, IsPacked = true)]
	public uint[] paid_level; // 0x50

	// Methods

	// RVA: 0x3FBEAEC Offset: 0x3FBEAEC VA: 0x3FBEAEC
	public void .ctor() { }

	// RVA: 0x3FBEBB4 Offset: 0x3FBEBB4 VA: 0x3FBEBB4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
