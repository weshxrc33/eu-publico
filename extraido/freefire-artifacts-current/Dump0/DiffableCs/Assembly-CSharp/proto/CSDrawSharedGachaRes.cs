// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDrawSharedGachaRes // TypeDefIndex: 10066
{

	// Fields
	[ProtoMember(1)]
	public List<ExchangedAward> gacha_goods; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] unique_ids; // 0x18
	[ProtoMember(3)]
	public uint limit_purchase_count_one; // 0x20
	[ProtoMember(4)]
	public uint limit_purchase_count_ten; // 0x24
	[ProtoMember(5)]
	public uint limit_purchase_count_ten2; // 0x28
	[ProtoMember(6)]
	public uint limit_purchase_count_ten3; // 0x2C
	[ProtoMember(7)]
	public uint rare_lucky_points; // 0x30
	[ProtoMember(8)]
	public List<ExchangeItemNum> exchange_item_num; // 0x38
	[ProtoMember(9)]
	public uint actual_money; // 0x40
	[ProtoMember(10)]
	public SharedGachaPoolInfo pool_info; // 0x48
	[ProtoMember(11)]
	public bool need_force_switch; // 0x50
	[ProtoMember(12)]
	public ESharedGacha.DrawStatus draw_status; // 0x54
	[ProtoMember(13)]
	public long free_draw_last_time; // 0x58

	// Methods

	// RVA: 0x3DB9FC4 Offset: 0x3DB9FC4 VA: 0x3DB9FC4
	public void .ctor() { }
}
