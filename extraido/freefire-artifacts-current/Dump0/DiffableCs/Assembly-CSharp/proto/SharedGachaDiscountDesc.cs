// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SharedGachaDiscountDesc // TypeDefIndex: 11110
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint chest_sub_id; // 0x14
	[ProtoMember(3)]
	public uint discount_type; // 0x18
	[ProtoMember(4)]
	public long discount_start_time_stamp; // 0x20
	[ProtoMember(5)]
	public long discount_end_time_stamp; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] discount_price_one; // 0x30
	[ProtoMember(7)]
	public List<DiscountMultiPrice> discount_multi_price_list; // 0x38

	// Methods

	// RVA: 0x41B18DC Offset: 0x41B18DC VA: 0x41B18DC
	public void .ctor() { }
}
