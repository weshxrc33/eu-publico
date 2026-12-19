// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventLobbyIconDesc : IMessage // TypeDefIndex: 10514
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint title; // 0x14
	[ProtoMember(3)]
	public uint icon_url; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string icon_effect; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string fly_effect; // 0x28
	[ProtoMember(6)]
	public uint banner_cdn; // 0x30
	[ProtoMember(7)]
	public uint banner_content; // 0x34
	[DefaultValue("")]
	[ProtoMember(8)]
	public string banner_appear_effect; // 0x38
	[ProtoMember(9)]
	[DefaultValue("")]
	public string banner_disappear_effect; // 0x40
	[ProtoMember(10)]
	public uint banner_duration; // 0x48
	[ProtoMember(11)]
	[DefaultValue("")]
	public string icon_sprite; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string banner_sprite; // 0x58

	// Methods

	// RVA: 0x3FB75A4 Offset: 0x3FB75A4 VA: 0x3FB75A4
	public void .ctor() { }

	// RVA: 0x3FB7658 Offset: 0x3FB7658 VA: 0x3FB7658 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
