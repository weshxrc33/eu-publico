// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomMilestoneProgressDesc // TypeDefIndex: 10528
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint stage_id; // 0x14
	[ProtoMember(3)]
	public uint stage_type; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string unlock_time; // 0x20
	[ProtoMember(5)]
	public uint stage_distance; // 0x28
	[ProtoMember(6)]
	public uint share_id; // 0x2C
	[ProtoMember(7)]
	public List<AwardDesc> award_items; // 0x30
	[ProtoMember(8)]
	public uint icon_lock_cdn_id; // 0x38
	[ProtoMember(9)]
	public uint icon_cdn_id; // 0x3C
	[ProtoMember(10)]
	public uint icon_claimed_cdn_id; // 0x40
	[ProtoMember(11)]
	public uint num_loc_id; // 0x44
	[ProtoMember(12)]
	public uint line_bg_cdn_id; // 0x48
	[ProtoMember(13)]
	public uint line_progress_cdn_id; // 0x4C
	[ProtoMember(14)]
	[DefaultValue("")]
	public string effect_id; // 0x50
	[ProtoMember(15)]
	public uint unlock_timestamp; // 0x58
	[ProtoMember(16)]
	public uint progress_bg_cdn_id; // 0x5C
	[ProtoMember(17)]
	public uint num_lock_loc_id; // 0x60

	// Methods

	// RVA: 0x3FB7B88 Offset: 0x3FB7B88 VA: 0x3FB7B88
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum StageType // TypeDefIndex: 10527
{

	// Fields
	public int value__; // 0x0
	public const CustomMilestoneProgressDesc.StageType StageTypeNormal = 0;
	public const CustomMilestoneProgressDesc.StageType StageTypeJackpot = 1;
	public const CustomMilestoneProgressDesc.StageType StageTypeCircle = 2;
}
