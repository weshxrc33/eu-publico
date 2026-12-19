// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class DeleteFileRequest // TypeDefIndex: 6436
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string filePath; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string rootType; // 0x18
	[ProtoMember(3)]
	public bool isDirectory; // 0x20

	// Methods

	// RVA: 0x398384C Offset: 0x398384C VA: 0x398384C
	public void .ctor() { }
}
