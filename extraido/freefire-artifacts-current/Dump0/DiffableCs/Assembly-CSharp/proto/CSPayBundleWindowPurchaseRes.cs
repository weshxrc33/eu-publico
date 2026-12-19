// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPayBundleWindowPurchaseRes // TypeDefIndex: 8365
{

	// Fields
	[ProtoMember(1)]
	public List<AwardDesc> awards; // 0x10
	[ProtoMember(2)]
	public uint purchase_times; // 0x18
	[ProtoMember(3)]
	public EStore.RebateCardBillStatus status; // 0x1C
	[ProtoMember(4)]
	public uint id; // 0x20

	// Methods

	// RVA: 0x3C95C78 Offset: 0x3C95C78 VA: 0x3C95C78
	public void .ctor() { }
}
