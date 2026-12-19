// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchStatsHippoMatchLeave // TypeDefIndex: 7590
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lock_region; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string noti_region; // 0x20
	[ProtoMember(4)]
	public ulong match_id; // 0x28
	[ProtoMember(5)]
	public uint match_mode; // 0x30
	[ProtoMember(6)]
	public uint game_mode; // 0x34
	[ProtoMember(7)]
	public HippoInventoryGSLeaveInfo leave_info; // 0x38
	[ProtoMember(8)]
	public ulong group_id; // 0x40
	[ProtoMember(9)]
	public ulong room_id; // 0x48
	[ProtoMember(10)]
	public bool only_unlock; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string unlock_reason; // 0x58

	// Methods

	// RVA: 0x3A95A58 Offset: 0x3A95A58 VA: 0x3A95A58
	public void .ctor() { }
}
