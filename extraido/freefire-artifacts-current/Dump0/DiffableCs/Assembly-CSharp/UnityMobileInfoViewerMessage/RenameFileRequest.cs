// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class RenameFileRequest // TypeDefIndex: 6438
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string oldPath; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string newName; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string rootType; // 0x20

	// Methods

	// RVA: 0x3983924 Offset: 0x3983924 VA: 0x3983924
	public void .ctor() { }
}
