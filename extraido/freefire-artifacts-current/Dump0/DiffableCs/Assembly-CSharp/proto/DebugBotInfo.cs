// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DebugBotInfo // TypeDefIndex: 9430
{

	// Fields
	[ProtoMember(1)]
	public uint bot_cnt; // 0x10
	[ProtoMember(2)]
	public uint bot_cnt_lv1; // 0x14
	[ProtoMember(3)]
	public uint bot_cnt_lv2; // 0x18
	[ProtoMember(4)]
	public uint bot_cnt_lv3; // 0x1C
	[ProtoMember(5)]
	public uint bot_cnt_lv4; // 0x20
	[ProtoMember(6)]
	public uint bot_cnt_lv5; // 0x24
	[ProtoMember(7)]
	public uint bot_cnt_lv6; // 0x28
	[ProtoMember(8)]
	public uint ai_cnt; // 0x2C
	[ProtoMember(9)]
	public List<AIInfo> ai_infos; // 0x30
	[ProtoMember(10)]
	public uint team_ai_cnt; // 0x38
	[ProtoMember(11)]
	public List<AIInfo> team_ai_infos; // 0x40
	[ProtoMember(12)]
	public uint teammate_ai_lv; // 0x48
	[ProtoMember(13)]
	public uint enemy_ai_lv; // 0x4C
	[ProtoMember(14)]
	public uint ai_screen_play; // 0x50
	[ProtoMember(15)]
	public EGameServer.AIType ai_type; // 0x54

	// Methods

	// RVA: 0x3DABBB4 Offset: 0x3DABBB4 VA: 0x3DABBB4
	public void .ctor() { }
}
