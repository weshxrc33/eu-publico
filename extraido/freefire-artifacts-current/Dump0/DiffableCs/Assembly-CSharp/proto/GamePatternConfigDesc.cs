// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GamePatternConfigDesc : IMessage // TypeDefIndex: 10798
{

	// Fields
	[ProtoMember(1)]
	public uint game_pattern; // 0x10
	[ProtoMember(2)]
	public uint game_mode; // 0x14
	[ProtoMember(3)]
	public uint match_mode; // 0x18
	[ProtoMember(4)]
	public uint mmr_lower; // 0x1C
	[ProtoMember(5)]
	public uint mmr_upper; // 0x20
	[ProtoMember(6)]
	public uint rank_lower; // 0x24
	[ProtoMember(7)]
	public uint rank_upper; // 0x28
	[ProtoMember(8)]
	[DefaultValue("")]
	public string game_pattern_title_icon; // 0x30
	[DefaultValue("")]
	[ProtoMember(9)]
	public string game_pattern_title_key; // 0x38
	[ProtoMember(10)]
	public uint level_lower; // 0x40
	[ProtoMember(11)]
	public uint level_upper; // 0x44

	// Methods

	// RVA: 0x3FC340C Offset: 0x3FC340C VA: 0x3FC340C
	public void .ctor() { }

	// RVA: 0x3FC3480 Offset: 0x3FC3480 VA: 0x3FC3480 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
