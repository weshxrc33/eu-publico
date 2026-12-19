// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class FileSystemEntry // TypeDefIndex: 6431
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string name; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string fullPath; // 0x18
	[ProtoMember(3)]
	public bool isDirectory; // 0x20
	[ProtoMember(4)]
	public long size; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string lastModified; // 0x30

	// Methods

	// RVA: 0x39835B4 Offset: 0x39835B4 VA: 0x39835B4
	public void .ctor() { }
}
