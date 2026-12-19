// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameBonusEventDesc : IMessage // TypeDefIndex: 10373
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint id; // 0x18
	[ProtoMember(7)]
	public uint match_mode; // 0x1C
	[ProtoMember(8)]
	public uint game_mode; // 0x20
	[ProtoMember(9)]
	public uint map_id; // 0x24
	[ProtoMember(10)]
	public int group_mode; // 0x28
	[ProtoMember(11)]
	public uint exp_bonus; // 0x2C
	[ProtoMember(12)]
	public uint gold_bonus; // 0x30
	[ProtoMember(13)]
	public uint gold_limit; // 0x34
	[ProtoMember(14)]
	public uint debris_limit; // 0x38
	[ProtoMember(15)]
	[DefaultValue("")]
	public string start_time; // 0x40
	[ProtoMember(16)]
	[DefaultValue("")]
	public string end_time; // 0x48
	[ProtoMember(17)]
	public long start_timestamp; // 0x50
	[ProtoMember(18)]
	public long end_timestamp; // 0x58

	// Methods

	// RVA: 0x3EBD750 Offset: 0x3EBD750 VA: 0x3EBD750
	public void .ctor() { }

	// RVA: 0x3EBD7D4 Offset: 0x3EBD7D4 VA: 0x3EBD7D4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
