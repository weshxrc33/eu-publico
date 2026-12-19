// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFlashStoreAccountInfoRes // TypeDefIndex: 8332
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint flash_store_id; // 0x18
	[ProtoMember(3)]
	public List<AccountFlashStorePurchase> account_flash_store_purchase; // 0x20

	// Methods

	// RVA: 0x3C950FC Offset: 0x3C950FC VA: 0x3C950FC
	public void .ctor() { }
}
