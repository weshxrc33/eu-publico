// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class CommandSetComponentEnableRequest // TypeDefIndex: 6411
{

	// Fields
	[ProtoMember(1)]
	public int gameobjectInstanceID; // 0x10
	[ProtoMember(2)]
	public int componentInstanceID; // 0x14
	[ProtoMember(3)]
	public bool enable; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string err; // 0x20

	// Methods

	// RVA: 0x3982CC4 Offset: 0x3982CC4 VA: 0x3982CC4
	public void .ctor() { }
}
