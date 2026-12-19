// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPurchaseLimitedChestRes // TypeDefIndex: 9010
{

	// Fields
	[ProtoMember(1)]
	public List<ExchangedAward> chest_goods; // 0x10
	[ProtoMember(2)]
	public bool has_big_reward; // 0x18
	[ProtoMember(3)]
	public uint prize_id; // 0x1C
	[ProtoMember(4)]
	public bool is_lucky_spin; // 0x20
	[ProtoMember(5)]
	public uint drawn_cnt; // 0x24

	// Methods

	// RVA: 0x3CA945C Offset: 0x3CA945C VA: 0x3CA945C
	public void .ctor() { }
}
