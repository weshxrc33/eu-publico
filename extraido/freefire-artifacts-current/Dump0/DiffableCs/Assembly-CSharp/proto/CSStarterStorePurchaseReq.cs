// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSStarterStorePurchaseReq // TypeDefIndex: 8337
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public ulong trans_id; // 0x18
	[ProtoMember(3)]
	public uint cnt; // 0x20
	[ProtoMember(4)]
	public bool is_gem_cost; // 0x24
	[ProtoMember(5)]
	public uint price; // 0x28

	// Methods

	// RVA: 0x3C95204 Offset: 0x3C95204 VA: 0x3C95204
	public void .ctor() { }
}
