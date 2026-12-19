// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class UnityMobileInfoViewerValue // TypeDefIndex: 6381
{

	// Fields
	[ProtoMember(1)]
	public UnityMobileInfoViewerValueType type; // 0x10
	[ProtoMember(2)]
	public byte[] value; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string valueName; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string typeName; // 0x28

	// Methods

	// RVA: 0x3982458 Offset: 0x3982458 VA: 0x3982458
	public void .ctor() { }
}
