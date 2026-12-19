// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class GetDirectoryResponse // TypeDefIndex: 6433
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string err; // 0x10
	[ProtoMember(2)]
	public List<FileSystemEntry> entries; // 0x18

	// Methods

	// RVA: 0x39836AC Offset: 0x39836AC VA: 0x39836AC
	public void .ctor() { }
}
