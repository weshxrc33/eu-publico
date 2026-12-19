// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MatchmakingTipsNewDesc : IMessage // TypeDefIndex: 10277
{

	// Fields
	[ProtoMember(1)]
	public uint tips_id; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint match_mode; // 0x18
	[ProtoMember(4)]
	public uint tips_time; // 0x1C
	[ProtoMember(5)]
	[DefaultValue("")]
	public string tips_key; // 0x20
	[ProtoMember(6)]
	public uint tips_rule_id; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string tips_rule_param1; // 0x30
	[DefaultValue("")]
	[ProtoMember(8)]
	public string tips_rule_param2; // 0x38
	[DefaultValue("")]
	[ProtoMember(9)]
	public string tips_rule_param3; // 0x40

	// Methods

	// RVA: 0x3DC02F4 Offset: 0x3DC02F4 VA: 0x3DC02F4
	public void .ctor() { }

	// RVA: 0x3DC0388 Offset: 0x3DC0388 VA: 0x3DC0388 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
