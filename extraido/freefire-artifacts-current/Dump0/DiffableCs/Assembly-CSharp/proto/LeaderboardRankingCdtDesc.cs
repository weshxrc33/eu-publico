// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LeaderboardRankingCdtDesc : IMessage // TypeDefIndex: 10990
{

	// Fields
	[ProtoMember(1)]
	public uint leaderboard_main_type; // 0x10
	[ProtoMember(2)]
	public bool is_open; // 0x14
	[ProtoMember(3)]
	public uint level; // 0x18
	[ProtoMember(4)]
	public uint min_rank_sort_id; // 0x1C
	[ProtoMember(5)]
	public uint kill; // 0x20
	[ProtoMember(6)]
	public uint games_played; // 0x24
	[ProtoMember(7)]
	public float kd; // 0x28
	[ProtoMember(8)]
	public float headshot_kill; // 0x2C
	[ProtoMember(9)]
	public float bullet_headshot; // 0x30

	// Methods

	// RVA: 0x40AE878 Offset: 0x40AE878 VA: 0x40AE878
	public void .ctor() { }

	// RVA: 0x40AE880 Offset: 0x40AE880 VA: 0x40AE880 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
