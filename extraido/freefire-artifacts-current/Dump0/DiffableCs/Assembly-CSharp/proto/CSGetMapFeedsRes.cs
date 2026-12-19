// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMapFeedsRes // TypeDefIndex: 9940
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetMapFeedsRes.WorkshopInfoWithQuality> infos; // 0x10
	[ProtoMember(2)]
	public List<string> index; // 0x18
	[ProtoMember(3)]
	public bool has_more; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string strategy; // 0x28

	// Methods

	// RVA: 0x3DB6434 Offset: 0x3DB6434 VA: 0x3DB6434
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class WorkshopInfoWithQuality // TypeDefIndex: 9939
{

	// Fields
	[ProtoMember(1)]
	public WorkshopBasicInfo info; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string quality; // 0x18

	// Methods

	// RVA: 0x3DB6540 Offset: 0x3DB6540 VA: 0x3DB6540
	public void .ctor() { }
}
