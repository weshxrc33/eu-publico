// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSVeteranStorePurchaseReq // TypeDefIndex: 9381
{

	// Fields
	[ProtoMember(1)]
	public uint pool; // 0x10
	[ProtoMember(2)]
	public uint sort; // 0x14
	[ProtoMember(3)]
	public uint count; // 0x18
	[ProtoMember(4)]
	public EInventory.CurrencyType currency_type; // 0x1C
	[ProtoMember(5)]
	public uint price; // 0x20
	[ProtoMember(6)]
	public uint item_id; // 0x24

	// Methods

	// RVA: 0x3CB3C78 Offset: 0x3CB3C78 VA: 0x3CB3C78
	public void .ctor() { }
}
