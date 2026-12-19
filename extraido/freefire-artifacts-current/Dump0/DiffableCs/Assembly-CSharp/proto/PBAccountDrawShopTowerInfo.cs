// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PBAccountDrawShopTowerInfo // TypeDefIndex: 9985
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint shop_id; // 0x18
	[ProtoMember(3)]
	public uint pity_cnt; // 0x1C
	[ProtoMember(4)]
	public uint token_cnt; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] shop_goods; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] purchased_goods; // 0x30
	[ProtoMember(7)]
	public long free_purchase_time; // 0x38
	[ProtoMember(8)]
	public uint limit_dis_cnt_one; // 0x40
	[ProtoMember(9)]
	public uint limit_dis_cnt_multi; // 0x44
	[ProtoMember(10)]
	public uint daily_dis_cnt_one; // 0x48
	[ProtoMember(11)]
	public long daily_dis_one_time; // 0x50
	[ProtoMember(12)]
	public uint daily_dis_cnt_multi; // 0x58
	[ProtoMember(13)]
	public long daily_dis_multi_time; // 0x60
	[ProtoMember(14, IsPacked = true)]
	public uint[] reward_info; // 0x68

	// Methods

	// RVA: 0x3DB8430 Offset: 0x3DB8430 VA: 0x3DB8430
	public void .ctor() { }
}
