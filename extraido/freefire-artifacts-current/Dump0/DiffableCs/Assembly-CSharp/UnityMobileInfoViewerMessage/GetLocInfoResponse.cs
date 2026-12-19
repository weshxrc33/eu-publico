// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class GetLocInfoResponse // TypeDefIndex: 6409
{

	// Fields
	[ProtoMember(1)]
	public bool exist; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string translation; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string err; // 0x20

	// Methods

	// RVA: 0x3982BDC Offset: 0x3982BDC VA: 0x3982BDC
	public void .ctor() { }
}
