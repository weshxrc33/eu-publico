// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HelperMessageDesc : IMessage // TypeDefIndex: 10906
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] game_mode; // 0x18
	[ProtoMember(3)]
	public uint trigger_event; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public int[] condition1; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public int[] sub_condition1; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public int[] condition2; // 0x38
	[ProtoMember(7, IsPacked = true)]
	public int[] sub_condition2; // 0x40
	[ProtoMember(8)]
	public uint player_type; // 0x48
	[ProtoMember(9)]
	public uint weight; // 0x4C
	[ProtoMember(10)]
	[DefaultValue("")]
	public string title; // 0x50
	[ProtoMember(11)]
	[DefaultValue("")]
	public string content; // 0x58
	[ProtoMember(12)]
	[DefaultValue("")]
	public string url; // 0x60
	[ProtoMember(13)]
	public uint go_pos; // 0x68
	[DefaultValue("")]
	[ProtoMember(14)]
	public string sub_go_pos; // 0x70
	[DefaultValue("")]
	[ProtoMember(15)]
	public string jump1; // 0x78
	[ProtoMember(16)]
	[DefaultValue("")]
	public string jump_key1; // 0x80
	[ProtoMember(17)]
	[DefaultValue("")]
	public string jump2; // 0x88
	[DefaultValue("")]
	[ProtoMember(18)]
	public string jump_key2; // 0x90
	[ProtoMember(19)]
	[DefaultValue("")]
	public string jump3; // 0x98
	[DefaultValue("")]
	[ProtoMember(20)]
	public string jump_key3; // 0xA0
	[ProtoMember(21)]
	public long start_time; // 0xA8
	[ProtoMember(22)]
	public long end_time; // 0xB0

	// Methods

	// RVA: 0x40AADA4 Offset: 0x40AADA4 VA: 0x40AADA4
	public void .ctor() { }

	// RVA: 0x40AAE98 Offset: 0x40AAE98 VA: 0x40AAE98 Slot: 4
	public void ParseFrom(ProtoReader reader) { }

	// RVA: 0x40AB25C Offset: 0x40AB25C VA: 0x40AB25C
	public bool GameModeMatch(uint mode) { }

	// RVA: 0x40AB2B0 Offset: 0x40AB2B0 VA: 0x40AB2B0
	public string GetModifyUrl() { }
}
