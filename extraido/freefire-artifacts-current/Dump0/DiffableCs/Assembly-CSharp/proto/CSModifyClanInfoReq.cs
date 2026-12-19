// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSModifyClanInfoReq // TypeDefIndex: 7965
{

	// Fields
	[ProtoMember(1)]
	public ulong clan_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string announcement; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string slogan; // 0x20
	[ProtoMember(4)]
	public uint entry_type; // 0x28
	[ProtoMember(5)]
	public uint area_id; // 0x2C
	[ProtoMember(6)]
	public uint play_style; // 0x30
	[ProtoMember(7)]
	public uint entry_level; // 0x34
	[ProtoMember(8)]
	public uint entry_rank; // 0x38
	[ProtoMember(9)]
	public uint clan_badge_id; // 0x3C
	[ProtoMember(10)]
	public uint entry_cs_rank; // 0x40
	[ProtoMember(11, IsPacked = true)]
	public uint[] tags; // 0x48
	[ProtoMember(12)]
	public uint frame_id; // 0x50
	[ProtoMember(13)]
	public bool use_custom_badge; // 0x54

	// Methods

	// RVA: 0x3BA26A0 Offset: 0x3BA26A0 VA: 0x3BA26A0
	public void .ctor() { }
}
