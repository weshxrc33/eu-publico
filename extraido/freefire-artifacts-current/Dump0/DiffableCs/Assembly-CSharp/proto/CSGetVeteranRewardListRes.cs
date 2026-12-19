// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVeteranRewardListRes // TypeDefIndex: 7890
{

	// Fields
	[ProtoMember(1)]
	public bool is_veteran; // 0x10
	[ProtoMember(2)]
	public List<VeteranRewardItem> rewards; // 0x18
	[ProtoMember(5, IsPacked = true)]
	public uint[] random_task; // 0x20
	[ProtoMember(6)]
	public uint activeness; // 0x28
	[ProtoMember(8)]
	public bool is_return_login; // 0x2C
	[ProtoMember(10)]
	public EAttendance.VeteranLeaveDays leave_days_tag; // 0x30
	[ProtoMember(11)]
	public bool first_game_played; // 0x34
	[ProtoMember(12)]
	public List<AwardDesc> return_login_awards; // 0x38
	[ProtoMember(13)]
	public List<AwardDesc> first_game_awards; // 0x40
	[ProtoMember(14, IsPacked = true)]
	public uint[] claim_stage_award_id; // 0x48
	[ProtoMember(15)]
	public uint daily_task_id; // 0x50
	[ProtoMember(18)]
	public PreveteranInfo preveteran_info; // 0x58
	[ProtoMember(21)]
	public ulong return_at; // 0x60

	// Methods

	// RVA: 0x3B9DE54 Offset: 0x3B9DE54 VA: 0x3B9DE54
	public void .ctor() { }
}
