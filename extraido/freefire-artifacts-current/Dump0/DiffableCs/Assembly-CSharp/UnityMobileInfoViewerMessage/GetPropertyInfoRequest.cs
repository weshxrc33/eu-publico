// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class GetPropertyInfoRequest // TypeDefIndex: 6415
{

	// Fields
	[ProtoMember(1)]
	public int gameobjectInstanceID; // 0x10
	[ProtoMember(2)]
	public int componentInstanceID; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string aqn; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string err; // 0x20

	// Methods

	// RVA: 0x3982EB8 Offset: 0x3982EB8 VA: 0x3982EB8
	public void .ctor() { }
}
