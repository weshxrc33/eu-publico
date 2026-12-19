// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoadoutSchemeInfo // TypeDefIndex: 7404
{

	// Fields
	[ProtoMember(1)]
	public AccountLoadoutScheme loadout_scheme_info; // 0x10
	[ProtoMember(2)]
	public bool is_like; // 0x18
	[ProtoMember(3)]
	public uint head_pic; // 0x1C
	[ProtoMember(4)]
	public ExternalIconInfo external_icon_info; // 0x20
	[ProtoMember(5)]
	public BadgeInfo badge_info; // 0x28
	[ProtoMember(6)]
	public uint avatar_frame; // 0x30
	[ProtoMember(7)]
	public uint role; // 0x34

	// Methods

	// RVA: 0x3A92220 Offset: 0x3A92220 VA: 0x3A92220
	public void .ctor() { }
}
