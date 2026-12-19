// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRankingWarmMatchInfo // TypeDefIndex: 7313
{

	// Fields
	[ProtoMember(1)]
	public uint today_warm_cnt; // 0x10
	[ProtoMember(2)]
	public uint streak_lose; // 0x14
	[ProtoMember(3)]
	public uint season_id; // 0x18
	[ProtoMember(4)]
	public uint season_warm_cnt; // 0x1C
	[ProtoMember(5)]
	public long last_update_time; // 0x20
	[ProtoMember(6)]
	public uint streak_win; // 0x28
	[ProtoMember(7)]
	public uint veteran_warm_cnt; // 0x2C

	// Methods

	// RVA: 0x3A904A4 Offset: 0x3A904A4 VA: 0x3A904A4
	public void .ctor() { }
}
