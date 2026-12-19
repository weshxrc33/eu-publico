// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSearchWorkshopCodeReq // TypeDefIndex: 8859
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string workshop_code; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string language; // 0x18
	[ProtoMember(3)]
	public bool need_pgc_info; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string search_hot_word; // 0x28

	// Methods

	// RVA: 0x3CA2DF0 Offset: 0x3CA2DF0 VA: 0x3CA2DF0
	public void .ctor() { }
}
