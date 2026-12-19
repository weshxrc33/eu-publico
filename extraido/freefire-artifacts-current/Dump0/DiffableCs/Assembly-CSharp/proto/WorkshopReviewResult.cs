// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopReviewResult // TypeDefIndex: 7088
{

	// Fields
	[ProtoMember(1)]
	public WorkshopDirtyWords dirty_words; // 0x10
	[ProtoMember(2)]
	public WorkshopDirtyPictures dirty_pictures; // 0x18
	[ProtoMember(3)]
	public EWorkshop.ReviewResult result; // 0x20
	[ProtoMember(4)]
	public WorkshopDirtyPictures dirty_screenshots; // 0x28
	[ProtoMember(5)]
	public List<WorkshopWebAuditInfo> web_audit_infos; // 0x30
	[ProtoMember(6)]
	public long update_time; // 0x38
	[ProtoMember(7)]
	public bool is_map_cover_detect_failed; // 0x40

	// Methods

	// RVA: 0x3A8BD30 Offset: 0x3A8BD30 VA: 0x3A8BD30
	public void .ctor() { }
}
