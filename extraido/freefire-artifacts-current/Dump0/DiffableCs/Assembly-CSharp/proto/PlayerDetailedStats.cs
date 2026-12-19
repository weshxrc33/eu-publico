// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PlayerDetailedStats // TypeDefIndex: 6962
{

	// Fields
	[ProtoMember(1)]
	public uint deaths; // 0x10
	[ProtoMember(2)]
	public uint top10_times; // 0x14
	[ProtoMember(3)]
	public uint top_n_times; // 0x18
	[ProtoMember(4)]
	public uint distance_travelled; // 0x1C
	[ProtoMember(5)]
	public uint survival_time; // 0x20
	[ProtoMember(6)]
	public uint revives; // 0x24
	[ProtoMember(7)]
	public uint highest_kills; // 0x28
	[ProtoMember(8)]
	public uint damage; // 0x2C
	[ProtoMember(9)]
	public uint road_kills; // 0x30
	[ProtoMember(10)]
	public uint headshots; // 0x34
	[ProtoMember(11)]
	public uint headshot_kills; // 0x38
	[ProtoMember(12)]
	public uint knock_down; // 0x3C
	[ProtoMember(13)]
	public uint pick_ups; // 0x40
	[ProtoMember(14)]
	public double rating_points; // 0x48
	[ProtoMember(15)]
	public uint rating_enabled_games; // 0x50
	[ProtoMember(16)]
	public uint gold_medal_cnt; // 0x54
	[ProtoMember(17)]
	public uint silver_medal_cnt; // 0x58

	// Methods

	// RVA: 0x3A8975C Offset: 0x3A8975C VA: 0x3A8975C
	public void .ctor() { }
}
