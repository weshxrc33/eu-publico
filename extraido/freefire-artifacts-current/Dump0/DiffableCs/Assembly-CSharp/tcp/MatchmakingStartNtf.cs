// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingStartNtf // TypeDefIndex: 1983
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] map_ids; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x18
	[ProtoMember(3)]
	public uint difficulty; // 0x1C
	[ProtoMember(4)]
	public uint match_mode; // 0x20
	[ProtoMember(5)]
	public uint avg_wait_time_sec; // 0x24
	[ProtoMember(6)]
	public uint group_mode; // 0x28

	// Methods

	// RVA: 0x220ADF0 Offset: 0x220ADF0 VA: 0x220ADF0
	public void .ctor() { }
}
