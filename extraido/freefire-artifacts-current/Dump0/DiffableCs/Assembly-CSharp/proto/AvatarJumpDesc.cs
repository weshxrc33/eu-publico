// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarJumpDesc : IMessage // TypeDefIndex: 10365
{

	// Fields
	[ProtoMember(1)]
	public uint sort_id; // 0x10
	[ProtoMember(2)]
	public uint avatar_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string skill_jump_url; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string video_jump_url; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string training; // 0x30

	// Methods

	// RVA: 0x3EBD470 Offset: 0x3EBD470 VA: 0x3EBD470
	public void .ctor() { }

	// RVA: 0x3EBD504 Offset: 0x3EBD504 VA: 0x3EBD504 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
