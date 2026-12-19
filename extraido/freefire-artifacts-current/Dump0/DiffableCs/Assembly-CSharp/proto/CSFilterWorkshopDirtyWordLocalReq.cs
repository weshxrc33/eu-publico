// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFilterWorkshopDirtyWordLocalReq // TypeDefIndex: 8912
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string language; // 0x10
	[ProtoMember(2)]
	public List<WorkshopWordFilter> filter_contents; // 0x18

	// Methods

	// RVA: 0x3CA4EB0 Offset: 0x3CA4EB0 VA: 0x3CA4EB0
	public void .ctor() { }
}
