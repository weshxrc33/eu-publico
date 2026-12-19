// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBotAgentECADesc // TypeDefIndex: 10981
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint type; // 0x14
	[ProtoMember(3)]
	public uint priority; // 0x18
	[ProtoMember(4)]
	public uint source; // 0x1C
	[ProtoMember(5)]
	public bool enable; // 0x20
	[ProtoMember(6)]
	public List<string> params; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string action; // 0x30
	[ProtoMember(8)]
	public uint highlight_ui; // 0x38
	[ProtoMember(9)]
	public uint trigger_type; // 0x3C
	[DefaultValue("")]
	[ProtoMember(10)]
	public string match_mode; // 0x40
	[DefaultValue("")]
	[ProtoMember(11)]
	public string game_mode; // 0x48
	[DefaultValue("")]
	[ProtoMember(12)]
	public string group_mode; // 0x50
	[DefaultValue("")]
	[ProtoMember(13)]
	public string show_to_special_player; // 0x58
	[ProtoMember(14)]
	public bool trigger_once; // 0x60
	[ProtoMember(15)]
	public bool trigger_in_battle; // 0x61
	[ProtoMember(16)]
	public uint trigger_above_memory_level; // 0x64
	[DefaultValue("")]
	[ProtoMember(17)]
	public string cd; // 0x68

	// Methods

	// RVA: 0x40ADD00 Offset: 0x40ADD00 VA: 0x40ADD00
	public void .ctor() { }
}
