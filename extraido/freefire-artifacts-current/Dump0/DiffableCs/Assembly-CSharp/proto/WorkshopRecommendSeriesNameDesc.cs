// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopRecommendSeriesNameDesc // TypeDefIndex: 10699
{

	// Fields
	[ProtoMember(1)]
	public uint series_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string series_name; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long end_time; // 0x30

	// Methods

	// RVA: 0x3FBE018 Offset: 0x3FBE018 VA: 0x3FBE018
	public void .ctor() { }
}
