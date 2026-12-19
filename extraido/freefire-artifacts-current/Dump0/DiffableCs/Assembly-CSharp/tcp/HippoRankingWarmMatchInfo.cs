// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HippoRankingWarmMatchInfo // TypeDefIndex: 2314
{

	// Fields
	[ProtoMember(1)]
	public uint today_warm_cnt; // 0x10
	[ProtoMember(2)]
	public uint streak_lose; // 0x14
	[ProtoMember(3)]
	public long last_update_time; // 0x18
	[ProtoMember(4)]
	public uint streak_win; // 0x20
	[ProtoMember(5)]
	public uint new_player_warm_cnt; // 0x24
	[ProtoMember(6)]
	public uint lost_property; // 0x28

	// Methods

	// RVA: 0x220FEEC Offset: 0x220FEEC VA: 0x220FEEC
	public void .ctor() { }
}
