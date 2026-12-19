// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFlashStorePurchaseReq // TypeDefIndex: 8334
{

	// Fields
	[ProtoMember(1)]
	public uint flash_store_id; // 0x10
	[ProtoMember(2)]
	public uint store_id; // 0x14
	[ProtoMember(3)]
	public ulong trans_id; // 0x18
	[ProtoMember(4)]
	public uint cnt; // 0x20
	[ProtoMember(5)]
	public uint flash_gem_price; // 0x24
	[ProtoMember(6)]
	public uint gem_price; // 0x28

	// Methods

	// RVA: 0x3C95190 Offset: 0x3C95190 VA: 0x3C95190
	public void .ctor() { }
}
