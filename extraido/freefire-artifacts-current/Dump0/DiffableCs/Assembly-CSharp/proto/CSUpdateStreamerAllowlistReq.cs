// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSUpdateStreamerAllowlistReq // TypeDefIndex: 10216
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] add_account_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] remove_account_ids; // 0x18

	// Methods

	// RVA: 0x3DBC284 Offset: 0x3DBC284 VA: 0x3DBC284
	public void .ctor() { }
}
