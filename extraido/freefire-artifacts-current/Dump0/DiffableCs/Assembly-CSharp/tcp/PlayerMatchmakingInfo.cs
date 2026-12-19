// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PlayerMatchmakingInfo // TypeDefIndex: 1988
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] map_id; // 0x18
	[ProtoMember(3)]
	public EMatch.GameMode game_mode; // 0x20
	[ProtoMember(4)]
	public EMatch.MatchMode match_mode; // 0x24
	[ProtoMember(5)]
	public EMatchmaking.PlayerState state; // 0x28
	[ProtoMember(6)]
	public long create_time; // 0x30
	[ProtoMember(7)]
	public uint avg_wait_time_sec; // 0x38
	[ProtoMember(8)]
	public EMatch.GroupMode group_mode; // 0x3C
	[ProtoMember(9)]
	public uint difficulty; // 0x40

	// Methods

	// RVA: 0x220AE74 Offset: 0x220AE74 VA: 0x220AE74
	public void .ctor() { }
}
