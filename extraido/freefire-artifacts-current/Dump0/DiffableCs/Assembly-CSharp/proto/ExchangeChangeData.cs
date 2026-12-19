// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ExchangeChangeData // TypeDefIndex: 6612
{

	// Fields
	[ProtoMember(1)]
	public ulong trans_id; // 0x10
	[ProtoMember(2)]
	public List<Item> add_item_list; // 0x18
	[ProtoMember(3)]
	public List<Item> del_item_list; // 0x20
	[ProtoMember(4)]
	public int coins_delta; // 0x28
	[ProtoMember(5)]
	public int gems_delta; // 0x2C
	[ProtoMember(6)]
	public int gop_gems_delta; // 0x30
	[ProtoMember(7)]
	public EInventory.TransReason reason; // 0x34
	[ProtoMember(9)]
	public uint gop_gems; // 0x38
	[ProtoMember(10)]
	public ulong gop_total_topup; // 0x40
	[ProtoMember(11)]
	public ulong gop_total_free; // 0x48
	[ProtoMember(12)]
	public List<ExchangedAward> exchangeAward; // 0x50
	[ProtoMember(13)]
	public bool check_bundle; // 0x58
	[ProtoMember(14)]
	public ulong sub_reason; // 0x60
	[ProtoMember(15)]
	public List<HippoInventoryItem> hippo_add_items; // 0x68
	[ProtoMember(16)]
	public uint hippo_add_money; // 0x70
	[ProtoMember(17)]
	public uint gems_cost; // 0x74
	[ProtoMember(18)]
	public bool use_bundle_expire_time; // 0x78
	[ProtoMember(19)]
	public bool use_prime_gems; // 0x79
	[ProtoMember(20)]
	public int prime_gems_delta; // 0x7C

	// Methods

	// RVA: 0x39860E8 Offset: 0x39860E8 VA: 0x39860E8
	public void .ctor() { }
}
