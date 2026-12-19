// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopMatchmakingRule // TypeDefIndex: 7096
{

	// Fields
	[ProtoMember(1)]
	public uint min_player_cnt; // 0x10
	[ProtoMember(2)]
	public bool enable_halfway_join; // 0x14
	[ProtoMember(3)]
	public bool halfway_join_time_limited; // 0x15
	[ProtoMember(4)]
	public uint halfway_join_time; // 0x18
	[ProtoMember(5)]
	public bool halfway_join_player_cnt_limited; // 0x1C
	[ProtoMember(6)]
	public uint halfway_join_player_cnt; // 0x20
	[ProtoMember(7)]
	public bool enable_halfway_submit_match_stats; // 0x24
	[ProtoMember(8)]
	public bool enable_quick_start; // 0x25
	[ProtoMember(9)]
	public bool disable_cross_region; // 0x26

	// Methods

	// RVA: 0x3A8C270 Offset: 0x3A8C270 VA: 0x3A8C270
	public void .ctor() { }
}
