// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCupConfigReq // TypeDefIndex: 7705
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x18

	// Methods

	// RVA: 0x3A99348 Offset: 0x3A99348 VA: 0x3A99348
	public void .ctor() { }
}
