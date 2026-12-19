// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VoicePackageDesc : IMessage // TypeDefIndex: 10826
{

	// Fields
	[ProtoMember(1)]
	public uint item_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string bundle_cdn_link; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string uifx_color; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string color_set; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string item_cdn_link; // 0x30

	// Methods

	// RVA: 0x40A6590 Offset: 0x40A6590 VA: 0x40A6590
	public void .ctor() { }

	// RVA: 0x40A6624 Offset: 0x40A6624 VA: 0x40A6624 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
