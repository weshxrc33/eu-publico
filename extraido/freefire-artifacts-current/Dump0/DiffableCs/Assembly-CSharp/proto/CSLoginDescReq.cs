// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSLoginDescReq // TypeDefIndex: 8234
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string language; // 0x10
	[ProtoMember(2)]
	public uint platform; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string country_code; // 0x20
	[ProtoMember(4)]
	public uint client_type; // 0x28

	// Methods

	// RVA: 0x3BAD668 Offset: 0x3BAD668 VA: 0x3BAD668
	public void .ctor() { }
}
