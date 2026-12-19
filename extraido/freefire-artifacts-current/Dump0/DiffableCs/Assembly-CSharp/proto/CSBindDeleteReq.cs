// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBindDeleteReq // TypeDefIndex: 9391
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string primary_access_token; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string secondary_platform; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string secondary_uid; // 0x20

	// Methods

	// RVA: 0x3CB3F30 Offset: 0x3CB3F30 VA: 0x3CB3F30
	public void .ctor() { }
}
