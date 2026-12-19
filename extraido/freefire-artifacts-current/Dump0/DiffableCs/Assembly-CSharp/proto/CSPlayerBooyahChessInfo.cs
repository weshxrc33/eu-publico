// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSPlayerBooyahChessInfo // TypeDefIndex: 8673
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public EMiniGame.GameStatus game_status; // 0x18
	[ProtoMember(3)]
	public uint player_index; // 0x1C
	[ProtoMember(4)]
	public uint current_step; // 0x20
	[ProtoMember(5)]
	public uint current_weapon; // 0x24
	[ProtoMember(6)]
	public uint booyah_times; // 0x28
	[ProtoMember(7)]
	public Chessboard chessboard; // 0x30
	[ProtoMember(8)]
	public Circle current_circle; // 0x38
	[ProtoMember(9)]
	public uint current_reward_cnt; // 0x40
	[ProtoMember(10)]
	public uint total_reward_cnt; // 0x44
	[ProtoMember(11)]
	public bool is_booyah; // 0x48
	[ProtoMember(12)]
	public bool is_finish; // 0x49
	[ProtoMember(13)]
	public int booyah_index; // 0x4C
	[ProtoMember(14)]
	public uint play_times; // 0x50

	// Methods

	// RVA: 0x3C9F79C Offset: 0x3C9F79C VA: 0x3C9F79C
	public void .ctor() { }
}
