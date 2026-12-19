// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AdminDebugMatchmakingInfo // TypeDefIndex: 9428
{

	// Fields
	[ProtoMember(1)]
	public List<DebugAccountIDs> ingame_groups; // 0x10
	[ProtoMember(2)]
	public uint map_id; // 0x18
	[ProtoMember(3)]
	public uint game_mode; // 0x1C
	[ProtoMember(4)]
	public uint group_mode; // 0x20
	[ProtoMember(5)]
	public uint match_mode; // 0x24
	[ProtoMember(6)]
	public uint difficulty; // 0x28
	[ProtoMember(7)]
	public bool is_hacker; // 0x2C
	[ProtoMember(8)]
	public bool is_emulator; // 0x2D
	[ProtoMember(9)]
	public List<AccountIDCPingInfo> ping_list; // 0x30
	[ProtoMember(10)]
	[DefaultValue("")]
	public string idc; // 0x38
	[DefaultValue("")]
	[ProtoMember(11)]
	public string gameserver_addr; // 0x40
	[ProtoMember(12)]
	[DefaultValue("")]
	public string secret; // 0x48
	[ProtoMember(13)]
	public DebugBotInfo debug_bot_info; // 0x50
	[ProtoMember(14)]
	[DefaultValue("")]
	public string udp_mask; // 0x58
	[ProtoMember(15)]
	public uint layer_id; // 0x60
	[ProtoMember(16)]
	public bool is_semi_warm; // 0x64
	[ProtoMember(17)]
	public List<DebugSemiAINums> semi_ai_nums; // 0x68
	[ProtoMember(18)]
	public uint semi_ai_level; // 0x70
	[ProtoMember(20)]
	[DefaultValue("")]
	public string gp_player_id; // 0x78

	// Methods

	// RVA: 0x3DABA0C Offset: 0x3DABA0C VA: 0x3DABA0C
	public void .ctor() { }
}
