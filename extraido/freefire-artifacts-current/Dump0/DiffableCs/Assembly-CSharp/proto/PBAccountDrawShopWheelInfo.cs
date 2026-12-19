// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PBAccountDrawShopWheelInfo // TypeDefIndex: 9984
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint shop_id; // 0x18
	[ProtoMember(3)]
	public uint pity_cnt; // 0x1C
	[ProtoMember(4, IsPacked = true)]
	public uint[] shop_goods; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] purchased_goods; // 0x28
	[ProtoMember(6)]
	public long free_purchase_time; // 0x30
	[ProtoMember(7)]
	public uint limit_dis_cnt_one; // 0x38
	[ProtoMember(8)]
	public uint limit_dis_cnt_multi; // 0x3C
	[ProtoMember(9)]
	public uint daily_dis_cnt_one; // 0x40
	[ProtoMember(10)]
	public long daily_dis_one_time; // 0x48
	[ProtoMember(11)]
	public uint daily_dis_cnt_multi; // 0x50
	[ProtoMember(12)]
	public long daily_dis_multi_time; // 0x58
	[ProtoMember(13)]
	public DrawShopWheelExchangeInfo exchange_info; // 0x60

	// Methods

	// RVA: 0x3DB8428 Offset: 0x3DB8428 VA: 0x3DB8428
	public void .ctor() { }
}
