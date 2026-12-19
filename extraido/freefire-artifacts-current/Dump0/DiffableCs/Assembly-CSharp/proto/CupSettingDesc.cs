// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupSettingDesc : IMessage // TypeDefIndex: 10650
{

	// Fields
	[ProtoMember(1)]
	public uint cup_type; // 0x10
	[ProtoMember(2)]
	public uint cup_id; // 0x14
	[ProtoMember(3)]
	public uint game_mode; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string cup_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string mode_name; // 0x28
	[ProtoMember(6)]
	public bool disable_weapon_skin; // 0x30
	[ProtoMember(7)]
	public bool is_new; // 0x31
	[ProtoMember(9)]
	public bool tier_inherit; // 0x32
	[ProtoMember(10, IsPacked = true)]
	public uint[] ticket_item_id; // 0x38

	// Methods

	// RVA: 0x3FBC190 Offset: 0x3FBC190 VA: 0x3FBC190
	public void .ctor() { }

	// RVA: 0x3FBC204 Offset: 0x3FBC204 VA: 0x3FBC204 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
