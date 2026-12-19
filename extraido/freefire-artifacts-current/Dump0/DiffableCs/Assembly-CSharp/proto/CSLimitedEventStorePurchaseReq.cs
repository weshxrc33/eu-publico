// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLimitedEventStorePurchaseReq // TypeDefIndex: 8563
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint store_id; // 0x14
	[ProtoMember(3)]
	public uint sku_id; // 0x18
	[ProtoMember(4)]
	public uint cnt; // 0x1C
	[ProtoMember(5)]
	public uint currency_id; // 0x20
	[ProtoMember(6)]
	public uint currency_price; // 0x24

	// Methods

	// RVA: 0x3C9C4DC Offset: 0x3C9C4DC VA: 0x3C9C4DC
	public void .ctor() { }
}
