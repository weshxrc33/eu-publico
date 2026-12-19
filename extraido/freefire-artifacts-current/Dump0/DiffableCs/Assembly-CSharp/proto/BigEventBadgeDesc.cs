// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventBadgeDesc // TypeDefIndex: 10643
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint big_event_badge_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string desc; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string icon; // 0x28
	[ProtoMember(6)]
	public uint rare; // 0x30
	[ProtoMember(7)]
	public List<GoPosShow> go_pos_shows; // 0x38

	// Methods

	// RVA: 0x3FBBD88 Offset: 0x3FBBD88 VA: 0x3FBBD88
	public void .ctor() { }
}
