// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlatformSecondaryAccountBindReq // TypeDefIndex: 6673
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string secondary_open_id; // 0x10
	[ProtoMember(2)]
	public uint secondary_platform_type; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string secondary_access_token; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string access_token; // 0x28
	[ProtoMember(5)]
	public uint platform_type; // 0x30

	// Methods

	// RVA: 0x3A859CC Offset: 0x3A859CC VA: 0x3A859CC
	public void .ctor() { }
}
