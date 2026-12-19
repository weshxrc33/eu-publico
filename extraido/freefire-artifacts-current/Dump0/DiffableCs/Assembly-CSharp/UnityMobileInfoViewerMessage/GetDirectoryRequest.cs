// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class GetDirectoryRequest // TypeDefIndex: 6432
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string path; // 0x10
	[ProtoMember(2)]
	public bool recursive; // 0x18
	[ProtoMember(3)]
	public int maxDepth; // 0x1C
	[ProtoMember(4)]
	[DefaultValue("")]
	public string rootType; // 0x20

	// Methods

	// RVA: 0x3983638 Offset: 0x3983638 VA: 0x3983638
	public void .ctor() { }
}
