// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSDrawSharedGachaReq // TypeDefIndex: 10065
{

	// Fields
	[ProtoMember(1)]
	public ulong shared_gacha_id; // 0x10
	[ProtoMember(2)]
	public uint chest_id; // 0x18
	[ProtoMember(3)]
	public uint chest_sub_id; // 0x1C
	[ProtoMember(4)]
	public ELottery.ExchangeItemGroupType exchange_item_group; // 0x20
	[ProtoMember(5)]
	public uint money; // 0x24
	[ProtoMember(6)]
	public ELottery.CoinType coin_type; // 0x28
	[ProtoMember(7)]
	public int multi_index; // 0x2C
	[ProtoMember(8)]
	public bool is_prime; // 0x30
	[ProtoMember(9)]
	public ELottery.LotteryType draw_type; // 0x34
	[ProtoMember(10)]
	public ESharedGacha.PurchaseType purchase_type; // 0x38
	[ProtoMember(11)]
	public uint prime_gems; // 0x3C

	// Methods

	// RVA: 0x3DB9FBC Offset: 0x3DB9FBC VA: 0x3DB9FBC
	public void .ctor() { }
}
