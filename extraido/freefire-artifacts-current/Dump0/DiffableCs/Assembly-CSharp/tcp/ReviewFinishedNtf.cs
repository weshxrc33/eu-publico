// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ReviewFinishedNtf // TypeDefIndex: 2471
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public uint slot_type; // 0x14
	[ProtoMember(3)]
	public uint reward_general_times; // 0x18
	[ProtoMember(4)]
	public uint remain_reward_count; // 0x1C
	[ProtoMember(5)]
	public long update_time; // 0x20
	[ProtoMember(6)]
	[DefaultValue("")]
	public string workshop_code; // 0x28
	[ProtoMember(7)]
	public WorkshopReviewResult review_result; // 0x30
	[ProtoMember(8)]
	public uint slot_state; // 0x38
	[ProtoMember(9)]
	public bool is_map_cover_detect_failed; // 0x3C
	[ProtoMember(10)]
	[DefaultValue("")]
	public string original_workshop_code; // 0x40
	[ProtoMember(11)]
	public bool is_pre_release_version; // 0x48

	// Methods

	// RVA: 0x2317870 Offset: 0x2317870 VA: 0x2317870
	public void .ctor() { }
}
