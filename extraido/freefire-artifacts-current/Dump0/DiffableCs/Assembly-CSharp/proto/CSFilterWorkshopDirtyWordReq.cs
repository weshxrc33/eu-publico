// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFilterWorkshopDirtyWordReq // TypeDefIndex: 8910
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string language; // 0x10
	[ProtoMember(2)]
	public List<WorkshopWordFilter> filter_contents; // 0x18

	// Methods

	// RVA: 0x3CA4D6C Offset: 0x3CA4D6C VA: 0x3CA4D6C
	public void .ctor() { }
}
