// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPrimeStorePurchaseReq // TypeDefIndex: 8340
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint commodity_id; // 0x14
	[ProtoMember(3)]
	public ulong trans_id; // 0x18
	[ProtoMember(4)]
	public bool is_gem_cost; // 0x20
	[ProtoMember(5)]
	public uint price; // 0x24
	[ProtoMember(6)]
	public uint voucher_id; // 0x28

	// Methods

	// RVA: 0x3C95278 Offset: 0x3C95278 VA: 0x3C95278
	public void .ctor() { }
}
