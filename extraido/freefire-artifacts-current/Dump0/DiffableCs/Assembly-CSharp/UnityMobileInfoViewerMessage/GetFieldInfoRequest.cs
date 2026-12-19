// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class GetFieldInfoRequest // TypeDefIndex: 6413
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

	// RVA: 0x3982D8C Offset: 0x3982D8C VA: 0x3982D8C
	public void .ctor() { }
}
