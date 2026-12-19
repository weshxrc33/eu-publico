// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class UploadFileRequest // TypeDefIndex: 6440
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string targetPath; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string fileName; // 0x18
	[ProtoMember(3)]
	public byte[] fileContent; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string rootType; // 0x28
	[ProtoMember(5)]
	public bool overwrite; // 0x30

	// Methods

	// RVA: 0x3983A1C Offset: 0x3983A1C VA: 0x3983A1C
	public void .ctor() { }
}
