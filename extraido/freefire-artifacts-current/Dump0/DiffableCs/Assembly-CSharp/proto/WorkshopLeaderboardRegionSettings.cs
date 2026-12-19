// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopLeaderboardRegionSettings // TypeDefIndex: 7105
{

	// Fields
	[ProtoMember(1)]
	public uint count; // 0x10
	[ProtoMember(2)]
	public long min_score; // 0x18
	[ProtoMember(3)]
	public long clear_start_time; // 0x20
	[ProtoMember(4)]
	public uint clear_interval_hours; // 0x28
	[ProtoMember(5)]
	public long last_clear_time; // 0x30
	[ProtoMember(6)]
	public uint clear_interval_unit; // 0x38
	[ProtoMember(7)]
	public bool disable_auto_clear; // 0x3C
	[ProtoMember(8)]
	public int timezone_offset; // 0x40
	[ProtoMember(9)]
	public bool timezone_set_by_player; // 0x44

	// Methods

	// RVA: 0x3A8C8E8 Offset: 0x3A8C8E8 VA: 0x3A8C8E8
	public void .ctor() { }
}
