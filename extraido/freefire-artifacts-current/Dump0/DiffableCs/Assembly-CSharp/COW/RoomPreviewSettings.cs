// Dll : Assembly-CSharp.dll
// Namespace: COW
[ProtoContract]
public class RoomPreviewSettings // TypeDefIndex: 24772
{

	// Fields
	[ProtoMember(1)]
	public uint room_setting; // 0x10
	[ProtoMember(2)]
	public uint room_setting2; // 0x14
	[ProtoMember(3)]
	public uint room_setting3; // 0x18
	[ProtoMember(4)]
	public bool is_room_afk_open; // 0x1C
	[ProtoMember(5)]
	public uint level_visual_style; // 0x20
	[ProtoMember(6)]
	public bool has_skill_restriction_summary; // 0x24
	[ProtoMember(7)]
	public uint banned_skill_count; // 0x28

	// Methods

	// RVA: 0x44DE458 Offset: 0x44DE458 VA: 0x44DE458
	public void .ctor() { }
}
