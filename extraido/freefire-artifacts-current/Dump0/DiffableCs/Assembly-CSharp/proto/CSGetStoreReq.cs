// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetStoreReq // TypeDefIndex: 7750
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x20

	// Methods

	// RVA: 0x3A9A9D8 Offset: 0x3A9A9D8 VA: 0x3A9A9D8
	public void .ctor() { }
}
