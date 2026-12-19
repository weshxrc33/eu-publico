// Dll : Assembly-CSharp.dll
// Namespace: UnityMobileInfoViewerMessage
[ProtoContract]
public class OptionalFileInfoResponse // TypeDefIndex: 6423
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string err; // 0x10
	[ProtoMember(2)]
	public List<ABFileInfo> fileInfos; // 0x18

	// Methods

	// RVA: 0x398318C Offset: 0x398318C VA: 0x398318C
	public void .ctor() { }
}
