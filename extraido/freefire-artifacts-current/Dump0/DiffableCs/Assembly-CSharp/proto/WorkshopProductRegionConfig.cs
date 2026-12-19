// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopProductRegionConfig // TypeDefIndex: 7140
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public WorkshopProductSchedule schedule; // 0x18
	[ProtoMember(3)]
	public EWorkshop.ProductStatus product_status; // 0x20

	// Methods

	// RVA: 0x3A8D710 Offset: 0x3A8D710 VA: 0x3A8D710
	public void .ctor() { }
}
