// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OccupationDesc : IMessage // TypeDefIndex: 10894
{

	// Fields
	[ProtoMember(1)]
	public uint occupation_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string name; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string icon; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string desc; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] proficiency_inherit_point_formers; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] proficiency_inherit_point_afters; // 0x38
	[ProtoMember(7)]
	public uint loadout_entry_id; // 0x40
	[ProtoMember(8)]
	[DefaultValue("")]
	public string jump_url; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string share_text; // 0x50
	[ProtoMember(10)]
	public uint elite_level; // 0x58
	[DefaultValue("")]
	[ProtoMember(11)]
	public string elite_icon; // 0x60
	[ProtoMember(12)]
	[DefaultValue("")]
	public string elite_name; // 0x68

	// Methods

	// RVA: 0x40AA140 Offset: 0x40AA140 VA: 0x40AA140
	public void .ctor() { }

	// RVA: 0x40AA204 Offset: 0x40AA204 VA: 0x40AA204 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
