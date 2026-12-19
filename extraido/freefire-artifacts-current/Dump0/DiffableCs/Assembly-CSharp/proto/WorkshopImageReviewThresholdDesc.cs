// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopImageReviewThresholdDesc // TypeDefIndex: 11069
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string audit_dimension; // 0x10
	[ProtoMember(2)]
	public double pass_review_threshold; // 0x18
	[ProtoMember(3)]
	public double ban_threshold; // 0x20

	// Methods

	// RVA: 0x40B1BD8 Offset: 0x40B1BD8 VA: 0x40B1BD8
	public void .ctor() { }
}
