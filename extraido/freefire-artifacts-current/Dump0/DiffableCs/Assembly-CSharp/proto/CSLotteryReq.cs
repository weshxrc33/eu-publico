// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLotteryReq // TypeDefIndex: 8204
{

	// Fields
	[ProtoMember(1)]
	public uint chest_id; // 0x10
	[ProtoMember(2)]
	public uint gacha_type; // 0x14
	[ProtoMember(3)]
	public uint chest_sub_id; // 0x18
	[ProtoMember(4)]
	public ELottery.ConsumeType consume_type; // 0x1C
	[ProtoMember(5)]
	public uint finite_jackpot; // 0x20
	[ProtoMember(6)]
	public uint finite_lottery_count; // 0x24
	[ProtoMember(7)]
	public uint show_type; // 0x28
	[ProtoMember(8)]
	public bool is_lucky_spin; // 0x2C
	[ProtoMember(10)]
	public uint mixed_item; // 0x30
	[ProtoMember(11)]
	public ELottery.ExchangeItemGroupType exchange_item_group; // 0x34
	[ProtoMember(12)]
	public uint money; // 0x38
	[ProtoMember(13)]
	public ELottery.CoinType coin_type; // 0x3C
	[ProtoMember(14)]
	public int multi_index; // 0x40
	[ProtoMember(15)]
	public uint prime_gems; // 0x44

	// Methods

	// RVA: 0x3BAAAA8 Offset: 0x3BAAAA8 VA: 0x3BAAAA8
	public void .ctor() { }
}
