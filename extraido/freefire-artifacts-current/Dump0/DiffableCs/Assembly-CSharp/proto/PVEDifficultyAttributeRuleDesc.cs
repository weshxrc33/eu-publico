// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PVEDifficultyAttributeRuleDesc // TypeDefIndex: 10836
{

	// Fields
	[ProtoMember(1)]
	public uint leaderboard_id; // 0x10
	[ProtoMember(2)]
	public uint attr_group; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string start_time; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string end_time; // 0x20
	[ProtoMember(5)]
	public uint game_mode; // 0x28
	[ProtoMember(6)]
	public uint difficulty; // 0x2C
	[ProtoMember(7)]
	public long start_timestamp; // 0x30
	[ProtoMember(8)]
	public long end_timestamp; // 0x38
	[ProtoMember(9, IsPacked = true)]
	public uint[] main_types; // 0x40

	// Methods

	// RVA: 0x40A6D08 Offset: 0x40A6D08 VA: 0x40A6D08
	public void .ctor() { }
}
