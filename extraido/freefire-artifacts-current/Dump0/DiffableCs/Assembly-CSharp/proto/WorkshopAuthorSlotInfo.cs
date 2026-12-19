// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAuthorSlotInfo // TypeDefIndex: 7076
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public EWorkshop.SlotState slot_state; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string workshop_code; // 0x18
	[ProtoMember(4)]
	public WorkshopBasicInfo workshop_basic_info; // 0x20
	[ProtoMember(5)]
	public WorkshopReviewResult review_result; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string picture; // 0x30
	[ProtoMember(7)]
	public uint soft_ban_id; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string original_workshop_code; // 0x40
	[ProtoMember(9)]
	public uint exposure_rank; // 0x48
	[ProtoMember(10)]
	public WorkshopLoadingInfo loading_info; // 0x50

	// Methods

	// RVA: 0x3A8B5F8 Offset: 0x3A8B5F8 VA: 0x3A8B5F8
	public void .ctor() { }
}
