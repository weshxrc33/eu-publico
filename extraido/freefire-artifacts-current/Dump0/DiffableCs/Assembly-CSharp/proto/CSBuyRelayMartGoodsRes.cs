// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBuyRelayMartGoodsRes // TypeDefIndex: 9866
{

	// Fields
	[ProtoMember(1)]
	public ExchangeChangeData awards; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] purchased_goods_ids; // 0x18
	[ProtoMember(3)]
	public RelayMartDiscountCodeInfo discount_code_info; // 0x20
	[ProtoMember(4)]
	public List<string> backup_codes_used; // 0x28

	// Methods

	// RVA: 0x3DB4D4C Offset: 0x3DB4D4C VA: 0x3DB4D4C
	public void .ctor() { }
}
