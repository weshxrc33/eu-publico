// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopRecommendSeriesInfo // TypeDefIndex: 7082
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string workshop_code; // 0x10
	[ProtoMember(2)]
	public uint order; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string cdn_url; // 0x20
	[ProtoMember(4)]
	public WorkshopBasicInfo workshop_basic_info; // 0x28

	// Methods

	// RVA: 0x3A8B8D0 Offset: 0x3A8B8D0 VA: 0x3A8B8D0
	public void .ctor() { }
}
