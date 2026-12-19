// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class ChangeValueRequest // TypeDefIndex: 6418
{

	// Fields
	[ProtoMember(1)]
	public int gameobjectInstanceID; // 0x10
	[ProtoMember(2)]
	public int componentInstanceID; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string url; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string value; // 0x20

	// Methods

	// RVA: 0x3982FEC Offset: 0x3982FEC VA: 0x3982FEC
	public void .ctor() { }
}
