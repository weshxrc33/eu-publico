// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class MatchmakingDropMatchReq // TypeDefIndex: 1984
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public EMatch.GameMode game_mode; // 0x18
	[ProtoMember(3)]
	public ulong client_match_id; // 0x20
	[ProtoMember(4)]
	public uint reason; // 0x28
	[ProtoMember(5)]
	public bool is_game_master; // 0x2C

	// Methods

	// RVA: 0x220ADF8 Offset: 0x220ADF8 VA: 0x220ADF8
	public void .ctor() { }
}
