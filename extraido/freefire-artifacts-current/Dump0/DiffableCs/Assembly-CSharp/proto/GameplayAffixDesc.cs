// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameplayAffixDesc : IMessage // TypeDefIndex: 10890
{

	// Fields
	[ProtoMember(1)]
	public uint game_mode; // 0x10
	[ProtoMember(3)]
	public uint hint_key_id; // 0x14
	[ProtoMember(4)]
	public long start_time; // 0x18
	[ProtoMember(5)]
	public long end_time; // 0x20
	[ProtoMember(6)]
	public bool is_open; // 0x28
	[ProtoMember(7, IsPacked = true)]
	public uint[] match_mode; // 0x30
	[ProtoMember(8, IsPacked = true)]
	public uint[] affix_id; // 0x38
	[ProtoMember(9)]
	public uint event_open_id; // 0x40
	[ProtoMember(11, IsPacked = true)]
	public uint[] affix_comb_ids; // 0x48

	// Methods

	// RVA: 0x40A9C18 Offset: 0x40A9C18 VA: 0x40A9C18
	public void .ctor() { }

	// RVA: 0x40A9C20 Offset: 0x40A9C20 VA: 0x40A9C20 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
