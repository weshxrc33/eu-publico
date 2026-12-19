// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetWorkshopRecommendSeriesInfoReq // TypeDefIndex: 8904
{

	// Fields
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x10
	[ProtoMember(3, IsPacked = true)]
	public uint[] series_ids; // 0x18

	// Methods

	// RVA: 0x3CA4B20 Offset: 0x3CA4B20 VA: 0x3CA4B20
	public void .ctor() { }
}
