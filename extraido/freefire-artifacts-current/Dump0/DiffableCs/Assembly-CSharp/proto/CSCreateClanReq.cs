// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSCreateClanReq // TypeDefIndex: 7954
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string clan_name; // 0x10
	[ProtoMember(2)]
	public ulong captain_id; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string announcement; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string slogan; // 0x28
	[ProtoMember(5)]
	public uint currency_type; // 0x30
	[ProtoMember(6)]
	public uint entry_type; // 0x34
	[ProtoMember(7)]
	public uint area_id; // 0x38
	[ProtoMember(8)]
	public uint play_style; // 0x3C
	[ProtoMember(9)]
	public uint entry_level; // 0x40
	[ProtoMember(10)]
	public uint entry_rank; // 0x44
	[ProtoMember(11)]
	public uint clan_badge_id; // 0x48
	[ProtoMember(12)]
	public uint entry_cs_rank; // 0x4C
	[ProtoMember(13, IsPacked = true)]
	public uint[] tags; // 0x50

	// Methods

	// RVA: 0x3BA2570 Offset: 0x3BA2570 VA: 0x3BA2570
	public void .ctor() { }
}
