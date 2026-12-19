// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAdminRelayMartGetDiscountCodeListReq // TypeDefIndex: 9979
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint relay_mart_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string lock_region; // 0x20

	// Methods

	// RVA: 0x3DB6DE0 Offset: 0x3DB6DE0 VA: 0x3DB6DE0
	public void .ctor() { }
}
