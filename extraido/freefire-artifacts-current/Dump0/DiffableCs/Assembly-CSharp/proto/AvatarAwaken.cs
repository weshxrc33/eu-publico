// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AvatarAwaken : IMessage // TypeDefIndex: 10358
{

	// Fields
	[ProtoMember(1)]
	public uint awaken_avatar_id; // 0x10
	[ProtoMember(2)]
	public uint original_avatar_id; // 0x14
	[ProtoMember(4)]
	[DefaultValue("")]
	public string awaken_cdn; // 0x18
	[ProtoMember(5)]
	[DefaultValue("")]
	public string unlock_time; // 0x20
	[ProtoMember(6)]
	public List<AwardDesc> awards; // 0x28
	[DefaultValue("")]
	[ProtoMember(7)]
	public string awaken_description; // 0x30
	[ProtoMember(8)]
	[DefaultValue("")]
	public string awaken_title; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string go_pos; // 0x40
	[DefaultValue("")]
	[ProtoMember(10)]
	public string end_time; // 0x48
	[ProtoMember(11)]
	public bool is_new; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string awaken_key_art_cdn; // 0x58
	[ProtoMember(13)]
	public long unlock_timestamp; // 0x60
	[ProtoMember(14)]
	public long end_timestamp; // 0x68

	// Methods

	// RVA: 0x3EBCCAC Offset: 0x3EBCCAC VA: 0x3EBCCAC
	public void .ctor() { }

	// RVA: 0x3EBCDC4 Offset: 0x3EBCDC4 VA: 0x3EBCDC4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
