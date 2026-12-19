// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlatformProfileReq // TypeDefIndex: 6670
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string token; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string external_id; // 0x18
	[ProtoMember(3)]
	public uint platform_sdk_id; // 0x20

	// Methods

	// RVA: 0x3A857F0 Offset: 0x3A857F0 VA: 0x3A857F0
	public void .ctor() { }
}
