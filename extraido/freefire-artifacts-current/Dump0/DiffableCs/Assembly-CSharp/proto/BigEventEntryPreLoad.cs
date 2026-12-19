// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventEntryPreLoad : IMessage // TypeDefIndex: 8566
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string start_time; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string end_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string title_cdn; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string award_bg_cdn; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string cdn_image; // 0x30

	// Methods

	// RVA: 0x3C9DA1C Offset: 0x3C9DA1C VA: 0x3C9DA1C
	public void .ctor() { }

	// RVA: 0x3C9DAC0 Offset: 0x3C9DAC0 VA: 0x3C9DAC0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
