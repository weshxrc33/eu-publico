// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SubmitWorkshopMatchStatsNTF // TypeDefIndex: 2469
{

	// Fields
	[ProtoMember(1)]
	public uint delta_exp; // 0x10
	[ProtoMember(2)]
	public uint delta_play_count; // 0x14
	[ProtoMember(3)]
	public uint play_duration; // 0x18
	[ProtoMember(4)]
	public uint account_total_exp; // 0x1C
	[ProtoMember(6)]
	public bool is_upper_weekly_limit_exp; // 0x20
	[ProtoMember(7)]
	public List<WorkshopCompletedAchievementInfo> newly_completed_achievements; // 0x28

	// Methods

	// RVA: 0x2317740 Offset: 0x2317740 VA: 0x2317740
	public void .ctor() { }
}
