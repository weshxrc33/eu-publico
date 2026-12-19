// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountVipCardInfosRes // TypeDefIndex: 8979
{

	// Fields
	[ProtoMember(1)]
	public List<VipCardInfo> infos; // 0x10
	[ProtoMember(2)]
	public List<VipCardPurchaseInfo> purchase_infos; // 0x18
	[ProtoMember(3)]
	public long timezone_offset_secs; // 0x20

	// Methods

	// RVA: 0x3CA6C28 Offset: 0x3CA6C28 VA: 0x3CA6C28
	public void .ctor() { }
}
