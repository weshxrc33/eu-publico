// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSubscribeWorkshopCodeReq // TypeDefIndex: 8854
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[ProtoMember(3)]
	public uint subscription_source; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string language; // 0x28

	// Methods

	// RVA: 0x3CA2C84 Offset: 0x3CA2C84 VA: 0x3CA2C84
	public void .ctor() { }
}
