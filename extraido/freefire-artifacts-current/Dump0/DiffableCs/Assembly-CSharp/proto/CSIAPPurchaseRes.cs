// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSIAPPurchaseRes // TypeDefIndex: 8347
{

	// Fields
	[ProtoMember(1)]
	public List<AwardDesc> awards; // 0x10
	[ProtoMember(2)]
	public EStore.RebateCardBillStatus status; // 0x18
	[ProtoMember(3)]
	public ExchangeChangeData exchange_awards; // 0x20
	[ProtoMember(4)]
	public uint store_id; // 0x28

	// Methods

	// RVA: 0x3C953FC Offset: 0x3C953FC VA: 0x3C953FC
	public void .ctor() { }
}
