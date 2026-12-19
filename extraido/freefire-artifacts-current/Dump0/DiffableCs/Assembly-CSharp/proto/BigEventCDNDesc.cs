// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventCDNDesc : IMessage // TypeDefIndex: 10610
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.EventID event_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string lanuage; // 0x18
	[ProtoMember(3)]
	public uint cdn_type; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string url; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string event_mission_url; // 0x30
	[ProtoMember(6)]
	public bool is_preload; // 0x38

	// Methods

	// RVA: 0x3FBA82C Offset: 0x3FBA82C VA: 0x3FBA82C
	public void .ctor() { }

	// RVA: 0x3FBA8B0 Offset: 0x3FBA8B0 VA: 0x3FBA8B0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
