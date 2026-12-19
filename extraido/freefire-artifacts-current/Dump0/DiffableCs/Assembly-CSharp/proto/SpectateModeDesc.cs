// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpectateModeDesc // TypeDefIndex: 10294
{

	// Fields
	[ProtoMember(1)]
	public uint match_mode; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint max_spectator_cnt; // 0x18
	[ProtoMember(4)]
	public bool is_currency_reward_open; // 0x1C
	[ProtoMember(5)]
	public bool is_spectate_like_open; // 0x1D

	// Methods

	// RVA: 0x3DC11A0 Offset: 0x3DC11A0 VA: 0x3DC11A0
	public void .ctor() { }
}
