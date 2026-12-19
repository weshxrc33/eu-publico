// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAdminRelayMartCreateDiscountCodeReq // TypeDefIndex: 9972
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint relay_mart_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string lock_region; // 0x20
	[ProtoMember(4)]
	public uint code_num; // 0x28

	// Methods

	// RVA: 0x3DB6AAC Offset: 0x3DB6AAC VA: 0x3DB6AAC
	public void .ctor() { }
}
